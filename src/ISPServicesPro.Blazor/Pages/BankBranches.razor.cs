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
using ISPServicesPro.BankBranches;
using ISPServicesPro.Permissions;
using ISPServicesPro.Shared;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Volo.Abp;
using Volo.Abp.Content;



namespace ISPServicesPro.Blazor.Pages
{
    public partial class BankBranches
    {
        
        
            
        
            
        protected List<Volo.Abp.BlazoriseUI.BreadcrumbItem> BreadcrumbItems = new List<Volo.Abp.BlazoriseUI.BreadcrumbItem>();
        protected PageToolbar Toolbar {get;} = new PageToolbar();
        protected bool ShowAdvancedFilters { get; set; }
        private IReadOnlyList<BankBranchWithNavigationPropertiesDto> BankBranchList { get; set; }
        private int PageSize { get; } = LimitedResultRequestDto.DefaultMaxResultCount;
        private int CurrentPage { get; set; } = 1;
        private string CurrentSorting { get; set; } = string.Empty;
        private int TotalCount { get; set; }
        private bool CanCreateBankBranch { get; set; }
        private bool CanEditBankBranch { get; set; }
        private bool CanDeleteBankBranch { get; set; }
        private BankBranchCreateDto NewBankBranch { get; set; }
        private Validations NewBankBranchValidations { get; set; } = new();
        private BankBranchUpdateDto EditingBankBranch { get; set; }
        private Validations EditingBankBranchValidations { get; set; } = new();
        private Guid EditingBankBranchId { get; set; }
        private Modal CreateBankBranchModal { get; set; } = new();
        private Modal EditBankBranchModal { get; set; } = new();
        private GetBankBranchesInput Filter { get; set; }
        private DataGridEntityActionsColumn<BankBranchWithNavigationPropertiesDto> EntityActionsColumn { get; set; } = new();
        protected string SelectedCreateTab = "bankBranch-create-tab";
        protected string SelectedEditTab = "bankBranch-edit-tab";
        private BankBranchWithNavigationPropertiesDto? SelectedBankBranch;
        private IReadOnlyList<LookupDto<Guid>> BanksCollection { get; set; } = new List<LookupDto<Guid>>();

        
        
        
        
        private List<BankBranchWithNavigationPropertiesDto> SelectedBankBranches { get; set; } = new();
        private bool AllBankBranchesSelected { get; set; }
        
        public BankBranches()
        {
            NewBankBranch = new BankBranchCreateDto();
            EditingBankBranch = new BankBranchUpdateDto();
            Filter = new GetBankBranchesInput
            {
                MaxResultCount = PageSize,
                SkipCount = (CurrentPage - 1) * PageSize,
                Sorting = CurrentSorting
            };
            BankBranchList = new List<BankBranchWithNavigationPropertiesDto>();
            
            
        }

        protected override async Task OnInitializedAsync()
        {
            await SetPermissionsAsync();
            await GetBankCollectionLookupAsync();


            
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
            BreadcrumbItems.Add(new Volo.Abp.BlazoriseUI.BreadcrumbItem(L["BankBranches"]));
            return ValueTask.CompletedTask;
        }

        protected virtual ValueTask SetToolbarItemsAsync()
        {
            Toolbar.AddButton(L["ExportToExcel"], async () =>{ await DownloadAsExcelAsync(); }, IconName.Download);
            
            Toolbar.AddButton(L["NewBankBranch"], async () =>
            {
                await OpenCreateBankBranchModalAsync();
            }, IconName.Add, requiredPolicyName: ISPServicesProPermissions.BankBranches.Create);

            return ValueTask.CompletedTask;
        }

        private async Task SetPermissionsAsync()
        {
            CanCreateBankBranch = await AuthorizationService
                .IsGrantedAsync(ISPServicesProPermissions.BankBranches.Create);
            CanEditBankBranch = await AuthorizationService
                            .IsGrantedAsync(ISPServicesProPermissions.BankBranches.Edit);
            CanDeleteBankBranch = await AuthorizationService
                            .IsGrantedAsync(ISPServicesProPermissions.BankBranches.Delete);
                            
                            
        }

        private async Task GetBankBranchesAsync()
        {
            Filter.MaxResultCount = PageSize;
            Filter.SkipCount = (CurrentPage - 1) * PageSize;
            Filter.Sorting = CurrentSorting;

            var result = await BankBranchesAppService.GetListAsync(Filter);
            BankBranchList = result.Items;
            TotalCount = (int)result.TotalCount;
            
            await ClearSelection();
        }

        protected virtual async Task SearchAsync()
        {
            CurrentPage = 1;
            await GetBankBranchesAsync();
            await InvokeAsync(StateHasChanged);
        }

        private async Task DownloadAsExcelAsync()
        {
            var token = (await BankBranchesAppService.GetDownloadTokenAsync()).Token;
            var remoteService = await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("ISPServicesPro") ?? await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("Default");
            var culture = CultureInfo.CurrentUICulture.Name ?? CultureInfo.CurrentCulture.Name;
            if(!culture.IsNullOrEmpty())
            {
                culture = "&culture=" + culture;
            }
            await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("Default");
            NavigationManager.NavigateTo($"{remoteService?.BaseUrl.EnsureEndsWith('/') ?? string.Empty}api/app/bank-branches/as-excel-file?DownloadToken={token}&FilterText={HttpUtility.UrlEncode(Filter.FilterText)}{culture}&Name={HttpUtility.UrlEncode(Filter.Name)}&Address={HttpUtility.UrlEncode(Filter.Address)}&OrderMin={Filter.OrderMin}&OrderMax={Filter.OrderMax}&IsActive={Filter.IsActive}&BankId={Filter.BankId}", forceLoad: true);
        }

        private async Task OnDataGridReadAsync(DataGridReadDataEventArgs<BankBranchWithNavigationPropertiesDto> e)
        {
            CurrentSorting = e.Columns
                .Where(c => c.SortDirection != SortDirection.Default)
                .Select(c => c.Field + (c.SortDirection == SortDirection.Descending ? " DESC" : ""))
                .JoinAsString(",");
            CurrentPage = e.Page;
            await GetBankBranchesAsync();
            await InvokeAsync(StateHasChanged);
        }

        private async Task OpenCreateBankBranchModalAsync()
        {
            NewBankBranch = new BankBranchCreateDto{
                
                BankId = BanksCollection.Select(i=>i.Id).FirstOrDefault(),

            };

            SelectedCreateTab = "bankBranch-create-tab";
            
            
            await NewBankBranchValidations.ClearAll();
            await CreateBankBranchModal.Show();
        }

        private async Task CloseCreateBankBranchModalAsync()
        {
            NewBankBranch = new BankBranchCreateDto{
                
                BankId = BanksCollection.Select(i=>i.Id).FirstOrDefault(),

            };
            await CreateBankBranchModal.Hide();
        }

        private async Task OpenEditBankBranchModalAsync(BankBranchWithNavigationPropertiesDto input)
        {
            SelectedEditTab = "bankBranch-edit-tab";
            
            
            var bankBranch = await BankBranchesAppService.GetWithNavigationPropertiesAsync(input.BankBranch.Id);
            
            EditingBankBranchId = bankBranch.BankBranch.Id;
            EditingBankBranch = ObjectMapper.Map<BankBranchDto, BankBranchUpdateDto>(bankBranch.BankBranch);
            
            await EditingBankBranchValidations.ClearAll();
            await EditBankBranchModal.Show();
        }

        private async Task DeleteBankBranchAsync(BankBranchWithNavigationPropertiesDto input)
        {
            await BankBranchesAppService.DeleteAsync(input.BankBranch.Id);
            await GetBankBranchesAsync();
        }

        private async Task CreateBankBranchAsync()
        {
            try
            {
                if (await NewBankBranchValidations.ValidateAll() == false)
                {
                    return;
                }

                await BankBranchesAppService.CreateAsync(NewBankBranch);
                await GetBankBranchesAsync();
                await CloseCreateBankBranchModalAsync();
            }
            catch (Exception ex)
            {
                await HandleErrorAsync(ex);
            }
        }

        private async Task CloseEditBankBranchModalAsync()
        {
            await EditBankBranchModal.Hide();
        }

        private async Task UpdateBankBranchAsync()
        {
            try
            {
                if (await EditingBankBranchValidations.ValidateAll() == false)
                {
                    return;
                }

                await BankBranchesAppService.UpdateAsync(EditingBankBranchId, EditingBankBranch);
                await GetBankBranchesAsync();
                await EditBankBranchModal.Hide();                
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
        protected virtual async Task OnAddressChangedAsync(string? address)
        {
            Filter.Address = address;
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
        protected virtual async Task OnBankIdChangedAsync(Guid? bankId)
        {
            Filter.BankId = bankId;
            await SearchAsync();
        }
        

        private async Task GetBankCollectionLookupAsync(string? newValue = null)
        {
            BanksCollection = (await BankBranchesAppService.GetBankLookupAsync(new LookupRequestDto { Filter = newValue })).Items;
        }





        private Task SelectAllItems()
        {
            AllBankBranchesSelected = true;
            
            return Task.CompletedTask;
        }

        private Task ClearSelection()
        {
            AllBankBranchesSelected = false;
            SelectedBankBranches.Clear();
            
            return Task.CompletedTask;
        }

        private Task SelectedBankBranchRowsChanged()
        {
            if (SelectedBankBranches.Count != PageSize)
            {
                AllBankBranchesSelected = false;
            }
            
            return Task.CompletedTask;
        }

        private async Task DeleteSelectedBankBranchesAsync()
        {
            var message = AllBankBranchesSelected ? L["DeleteAllRecords"].Value : L["DeleteSelectedRecords", SelectedBankBranches.Count].Value;
            
            if (!await UiMessageService.Confirm(message))
            {
                return;
            }

            if (AllBankBranchesSelected)
            {
                await BankBranchesAppService.DeleteAllAsync(Filter);
            }
            else
            {
                await BankBranchesAppService.DeleteByIdsAsync(SelectedBankBranches.Select(x => x.BankBranch.Id).ToList());
            }

            SelectedBankBranches.Clear();
            AllBankBranchesSelected = false;

            await GetBankBranchesAsync();
        }


    }
}
