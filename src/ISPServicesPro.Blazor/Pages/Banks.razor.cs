using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Globalization;
using System.IO;
using System.Web;
using Blazorise;
using Blazorise.DataGrid;
using Volo.Abp.BlazoriseUI.Components;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.AspNetCore.Components.Web.Theming.PageToolbars;
using ISPServicesPro.Banks;
using ISPServicesPro.Permissions;
using ISPServicesPro.Shared;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Volo.Abp;
using Volo.Abp.Content;



namespace ISPServicesPro.Blazor.Pages
{
    public partial class Banks
    {
        
        
            
        
            
        protected List<Volo.Abp.BlazoriseUI.BreadcrumbItem> BreadcrumbItems = new List<Volo.Abp.BlazoriseUI.BreadcrumbItem>();
        protected PageToolbar Toolbar {get;} = new PageToolbar();
        protected bool ShowAdvancedFilters { get; set; }
        private IReadOnlyList<BankDto> BankList { get; set; }
        private int PageSize { get; } = LimitedResultRequestDto.DefaultMaxResultCount;
        private int CurrentPage { get; set; } = 1;
        private string CurrentSorting { get; set; } = string.Empty;
        private int TotalCount { get; set; }
        private bool CanCreateBank { get; set; }
        private bool CanEditBank { get; set; }
        private bool CanDeleteBank { get; set; }
        private BankCreateDto NewBank { get; set; }
        private Validations NewBankValidations { get; set; } = new();
        private BankUpdateDto EditingBank { get; set; }
        private Validations EditingBankValidations { get; set; } = new();
        private Guid EditingBankId { get; set; }
        private Modal CreateBankModal { get; set; } = new();
        private Modal EditBankModal { get; set; } = new();
        private GetBanksInput Filter { get; set; }
        private DataGridEntityActionsColumn<BankDto> EntityActionsColumn { get; set; } = new();
        protected string SelectedCreateTab = "bank-create-tab";
        protected string SelectedEditTab = "bank-edit-tab";
        private BankDto? SelectedBank;
        
        
        
        
        
        private List<BankDto> SelectedBanks { get; set; } = new();
        private bool AllBanksSelected { get; set; }
        
        public Banks()
        {
            NewBank = new BankCreateDto();
            EditingBank = new BankUpdateDto();
            Filter = new GetBanksInput
            {
                MaxResultCount = PageSize,
                SkipCount = (CurrentPage - 1) * PageSize,
                Sorting = CurrentSorting
            };
            BankList = new List<BankDto>();
            
            
        }

        protected override async Task OnInitializedAsync()
        {
            await SetPermissionsAsync();
            
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                
                await SetBreadcrumbItemsAsync();
                await SetToolbarItemsAsync();
                await InvokeAsync(StateHasChanged);
            }
        }  

        protected virtual ValueTask SetBreadcrumbItemsAsync()
        {
            BreadcrumbItems.Add(new Volo.Abp.BlazoriseUI.BreadcrumbItem(L["Banks"]));
            return ValueTask.CompletedTask;
        }

        protected virtual ValueTask SetToolbarItemsAsync()
        {
            Toolbar.AddButton(L["ExportToExcel"], async () =>{ await DownloadAsExcelAsync(); }, IconName.Download);
            
            Toolbar.AddButton(L["NewBank"], async () =>
            {
                await OpenCreateBankModalAsync();
            }, IconName.Add, requiredPolicyName: ISPServicesProPermissions.Banks.Create);

            return ValueTask.CompletedTask;
        }

        private async Task SetPermissionsAsync()
        {
            CanCreateBank = await AuthorizationService
                .IsGrantedAsync(ISPServicesProPermissions.Banks.Create);
            CanEditBank = await AuthorizationService
                            .IsGrantedAsync(ISPServicesProPermissions.Banks.Edit);
            CanDeleteBank = await AuthorizationService
                            .IsGrantedAsync(ISPServicesProPermissions.Banks.Delete);
                            
                            
        }

        private async Task GetBanksAsync()
        {
            Filter.MaxResultCount = PageSize;
            Filter.SkipCount = (CurrentPage - 1) * PageSize;
            Filter.Sorting = CurrentSorting;

            var result = await BanksAppService.GetListAsync(Filter);
            BankList = result.Items;
            TotalCount = (int)result.TotalCount;
            
            await ClearSelection();
        }

        protected virtual async Task SearchAsync()
        {
            CurrentPage = 1;
            await GetBanksAsync();
            await InvokeAsync(StateHasChanged);
        }

        private async Task DownloadAsExcelAsync()
        {
            var token = (await BanksAppService.GetDownloadTokenAsync()).Token;
            var remoteService = await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("ISPServicesPro") ?? await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("Default");
            var culture = CultureInfo.CurrentUICulture.Name ?? CultureInfo.CurrentCulture.Name;
            if(!culture.IsNullOrEmpty())
            {
                culture = "&culture=" + culture;
            }
            await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("Default");
            NavigationManager.NavigateTo($"{remoteService?.BaseUrl.EnsureEndsWith('/') ?? string.Empty}api/app/banks/as-excel-file?DownloadToken={token}&FilterText={HttpUtility.UrlEncode(Filter.FilterText)}{culture}&Name={HttpUtility.UrlEncode(Filter.Name)}&OrderMin={Filter.OrderMin}&OrderMax={Filter.OrderMax}&IsActive={Filter.IsActive}", forceLoad: true);
        }

        private async Task OnDataGridReadAsync(DataGridReadDataEventArgs<BankDto> e)
        {
            CurrentSorting = e.Columns
                .Where(c => c.SortDirection != SortDirection.Default)
                .Select(c => c.Field + (c.SortDirection == SortDirection.Descending ? " DESC" : ""))
                .JoinAsString(",");
            CurrentPage = e.Page;
            await GetBanksAsync();
            await InvokeAsync(StateHasChanged);
        }

        private async Task OpenCreateBankModalAsync()
        {
            NewBank = new BankCreateDto{
                
                
            };

            SelectedCreateTab = "bank-create-tab";
            
            
            await NewBankValidations.ClearAll();
            await CreateBankModal.Show();
        }

        private async Task CloseCreateBankModalAsync()
        {
            NewBank = new BankCreateDto{
                
                
            };
            await CreateBankModal.Hide();
        }

        private async Task OpenEditBankModalAsync(BankDto input)
        {
            SelectedEditTab = "bank-edit-tab";
            
            
            var bank = await BanksAppService.GetAsync(input.Id);
            
            EditingBankId = bank.Id;
            EditingBank = ObjectMapper.Map<BankDto, BankUpdateDto>(bank);
            
            await EditingBankValidations.ClearAll();
            await EditBankModal.Show();
        }

        private async Task DeleteBankAsync(BankDto input)
        {
            await BanksAppService.DeleteAsync(input.Id);
            await GetBanksAsync();
        }

        private async Task CreateBankAsync()
        {
            try
            {
                if (await NewBankValidations.ValidateAll() == false)
                {
                    return;
                }

                await BanksAppService.CreateAsync(NewBank);
                await GetBanksAsync();
                await CloseCreateBankModalAsync();
            }
            catch (Exception ex)
            {
                await HandleErrorAsync(ex);
            }
        }

        private async Task CloseEditBankModalAsync()
        {
            await EditBankModal.Hide();
        }

        private async Task UpdateBankAsync()
        {
            try
            {
                if (await EditingBankValidations.ValidateAll() == false)
                {
                    return;
                }

                await BanksAppService.UpdateAsync(EditingBankId, EditingBank);
                await GetBanksAsync();
                await EditBankModal.Hide();                
            }
            catch (Exception ex)
            {
                await HandleErrorAsync(ex);
            }
        }

        private void OnSelectedCreateTabChanged(string name)
        {
            SelectedCreateTab = name;
        }

        private void OnSelectedEditTabChanged(string name)
        {
            SelectedEditTab = name;
        }









        protected virtual async Task OnNameChangedAsync(string? name)
        {
            Filter.Name = name;
            await SearchAsync();
        }
        protected virtual async Task OnOrderMinChangedAsync(int? orderMin)
        {
            Filter.OrderMin = orderMin;
            await SearchAsync();
        }
        protected virtual async Task OnOrderMaxChangedAsync(int? orderMax)
        {
            Filter.OrderMax = orderMax;
            await SearchAsync();
        }
        protected virtual async Task OnIsActiveChangedAsync(bool? isActive)
        {
            Filter.IsActive = isActive;
            await SearchAsync();
        }
        





        private Task SelectAllItems()
        {
            AllBanksSelected = true;
            
            return Task.CompletedTask;
        }

        private Task ClearSelection()
        {
            AllBanksSelected = false;
            SelectedBanks.Clear();
            
            return Task.CompletedTask;
        }

        private Task SelectedBankRowsChanged()
        {
            if (SelectedBanks.Count != PageSize)
            {
                AllBanksSelected = false;
            }
            
            return Task.CompletedTask;
        }

        private async Task DeleteSelectedBanksAsync()
        {
            var message = AllBanksSelected ? L["DeleteAllRecords"].Value : L["DeleteSelectedRecords", SelectedBanks.Count].Value;
            
            if (!await UiMessageService.Confirm(message))
            {
                return;
            }

            if (AllBanksSelected)
            {
                await BanksAppService.DeleteAllAsync(Filter);
            }
            else
            {
                await BanksAppService.DeleteByIdsAsync(SelectedBanks.Select(x => x.Id).ToList());
            }

            SelectedBanks.Clear();
            AllBanksSelected = false;

            await GetBanksAsync();
        }


    }
}
