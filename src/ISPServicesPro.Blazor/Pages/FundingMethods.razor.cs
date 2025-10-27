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
using ISPServicesPro.FundingMethods;
using ISPServicesPro.Permissions;
using ISPServicesPro.Shared;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Volo.Abp;
using Volo.Abp.Content;



namespace ISPServicesPro.Blazor.Pages
{
    public partial class FundingMethods
    {
        
        
            
        
            
        protected List<Volo.Abp.BlazoriseUI.BreadcrumbItem> BreadcrumbItems = new List<Volo.Abp.BlazoriseUI.BreadcrumbItem>();
        protected PageToolbar Toolbar {get;} = new PageToolbar();
        protected bool ShowAdvancedFilters { get; set; }
        private IReadOnlyList<FundingMethodDto> FundingMethodList { get; set; }
        private int PageSize { get; } = LimitedResultRequestDto.DefaultMaxResultCount;
        private int CurrentPage { get; set; } = 1;
        private string CurrentSorting { get; set; } = string.Empty;
        private int TotalCount { get; set; }
        private bool CanCreateFundingMethod { get; set; }
        private bool CanEditFundingMethod { get; set; }
        private bool CanDeleteFundingMethod { get; set; }
        private FundingMethodCreateDto NewFundingMethod { get; set; }
        private Validations NewFundingMethodValidations { get; set; } = new();
        private FundingMethodUpdateDto EditingFundingMethod { get; set; }
        private Validations EditingFundingMethodValidations { get; set; } = new();
        private Guid EditingFundingMethodId { get; set; }
        private Modal CreateFundingMethodModal { get; set; } = new();
        private Modal EditFundingMethodModal { get; set; } = new();
        private GetFundingMethodsInput Filter { get; set; }
        private DataGridEntityActionsColumn<FundingMethodDto> EntityActionsColumn { get; set; } = new();
        protected string SelectedCreateTab = "fundingMethod-create-tab";
        protected string SelectedEditTab = "fundingMethod-edit-tab";
        private FundingMethodDto? SelectedFundingMethod;
        
        
        
        
        
        private List<FundingMethodDto> SelectedFundingMethods { get; set; } = new();
        private bool AllFundingMethodsSelected { get; set; }
        
        public FundingMethods()
        {
            NewFundingMethod = new FundingMethodCreateDto();
            EditingFundingMethod = new FundingMethodUpdateDto();
            Filter = new GetFundingMethodsInput
            {
                MaxResultCount = PageSize,
                SkipCount = (CurrentPage - 1) * PageSize,
                Sorting = CurrentSorting
            };
            FundingMethodList = new List<FundingMethodDto>();
            
            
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
            BreadcrumbItems.Add(new Volo.Abp.BlazoriseUI.BreadcrumbItem(L["FundingMethods"]));
            return ValueTask.CompletedTask;
        }

        protected virtual ValueTask SetToolbarItemsAsync()
        {
            Toolbar.AddButton(L["ExportToExcel"], async () =>{ await DownloadAsExcelAsync(); }, IconName.Download);
            
            Toolbar.AddButton(L["NewFundingMethod"], async () =>
            {
                await OpenCreateFundingMethodModalAsync();
            }, IconName.Add, requiredPolicyName: ISPServicesProPermissions.FundingMethods.Create);

            return ValueTask.CompletedTask;
        }

        private async Task SetPermissionsAsync()
        {
            CanCreateFundingMethod = await AuthorizationService
                .IsGrantedAsync(ISPServicesProPermissions.FundingMethods.Create);
            CanEditFundingMethod = await AuthorizationService
                            .IsGrantedAsync(ISPServicesProPermissions.FundingMethods.Edit);
            CanDeleteFundingMethod = await AuthorizationService
                            .IsGrantedAsync(ISPServicesProPermissions.FundingMethods.Delete);
                            
                            
        }

        private async Task GetFundingMethodsAsync()
        {
            Filter.MaxResultCount = PageSize;
            Filter.SkipCount = (CurrentPage - 1) * PageSize;
            Filter.Sorting = CurrentSorting;

            var result = await FundingMethodsAppService.GetListAsync(Filter);
            FundingMethodList = result.Items;
            TotalCount = (int)result.TotalCount;
            
            await ClearSelection();
        }

        protected virtual async Task SearchAsync()
        {
            CurrentPage = 1;
            await GetFundingMethodsAsync();
            await InvokeAsync(StateHasChanged);
        }

        private async Task DownloadAsExcelAsync()
        {
            var token = (await FundingMethodsAppService.GetDownloadTokenAsync()).Token;
            var remoteService = await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("ISPServicesPro") ?? await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("Default");
            var culture = CultureInfo.CurrentUICulture.Name ?? CultureInfo.CurrentCulture.Name;
            if(!culture.IsNullOrEmpty())
            {
                culture = "&culture=" + culture;
            }
            await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("Default");
            NavigationManager.NavigateTo($"{remoteService?.BaseUrl.EnsureEndsWith('/') ?? string.Empty}api/app/funding-methods/as-excel-file?DownloadToken={token}&FilterText={HttpUtility.UrlEncode(Filter.FilterText)}{culture}&Title={HttpUtility.UrlEncode(Filter.Title)}&OrderMin={Filter.OrderMin}&OrderMax={Filter.OrderMax}&IsActive={Filter.IsActive}", forceLoad: true);
        }

        private async Task OnDataGridReadAsync(DataGridReadDataEventArgs<FundingMethodDto> e)
        {
            CurrentSorting = e.Columns
                .Where(c => c.SortDirection != SortDirection.Default)
                .Select(c => c.Field + (c.SortDirection == SortDirection.Descending ? " DESC" : ""))
                .JoinAsString(",");
            CurrentPage = e.Page;
            await GetFundingMethodsAsync();
            await InvokeAsync(StateHasChanged);
        }

        private async Task OpenCreateFundingMethodModalAsync()
        {
            NewFundingMethod = new FundingMethodCreateDto{
                
                
            };

            SelectedCreateTab = "fundingMethod-create-tab";
            
            
            await NewFundingMethodValidations.ClearAll();
            await CreateFundingMethodModal.Show();
        }

        private async Task CloseCreateFundingMethodModalAsync()
        {
            NewFundingMethod = new FundingMethodCreateDto{
                
                
            };
            await CreateFundingMethodModal.Hide();
        }

        private async Task OpenEditFundingMethodModalAsync(FundingMethodDto input)
        {
            SelectedEditTab = "fundingMethod-edit-tab";
            
            
            var fundingMethod = await FundingMethodsAppService.GetAsync(input.Id);
            
            EditingFundingMethodId = fundingMethod.Id;
            EditingFundingMethod = ObjectMapper.Map<FundingMethodDto, FundingMethodUpdateDto>(fundingMethod);
            
            await EditingFundingMethodValidations.ClearAll();
            await EditFundingMethodModal.Show();
        }

        private async Task DeleteFundingMethodAsync(FundingMethodDto input)
        {
            await FundingMethodsAppService.DeleteAsync(input.Id);
            await GetFundingMethodsAsync();
        }

        private async Task CreateFundingMethodAsync()
        {
            try
            {
                if (await NewFundingMethodValidations.ValidateAll() == false)
                {
                    return;
                }

                await FundingMethodsAppService.CreateAsync(NewFundingMethod);
                await GetFundingMethodsAsync();
                await CloseCreateFundingMethodModalAsync();
            }
            catch (Exception ex)
            {
                await HandleErrorAsync(ex);
            }
        }

        private async Task CloseEditFundingMethodModalAsync()
        {
            await EditFundingMethodModal.Hide();
        }

        private async Task UpdateFundingMethodAsync()
        {
            try
            {
                if (await EditingFundingMethodValidations.ValidateAll() == false)
                {
                    return;
                }

                await FundingMethodsAppService.UpdateAsync(EditingFundingMethodId, EditingFundingMethod);
                await GetFundingMethodsAsync();
                await EditFundingMethodModal.Hide();                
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









        protected virtual async Task OnTitleChangedAsync(string? title)
        {
            Filter.Title = title;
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
            AllFundingMethodsSelected = true;
            
            return Task.CompletedTask;
        }

        private Task ClearSelection()
        {
            AllFundingMethodsSelected = false;
            SelectedFundingMethods.Clear();
            
            return Task.CompletedTask;
        }

        private Task SelectedFundingMethodRowsChanged()
        {
            if (SelectedFundingMethods.Count != PageSize)
            {
                AllFundingMethodsSelected = false;
            }
            
            return Task.CompletedTask;
        }

        private async Task DeleteSelectedFundingMethodsAsync()
        {
            var message = AllFundingMethodsSelected ? L["DeleteAllRecords"].Value : L["DeleteSelectedRecords", SelectedFundingMethods.Count].Value;
            
            if (!await UiMessageService.Confirm(message))
            {
                return;
            }

            if (AllFundingMethodsSelected)
            {
                await FundingMethodsAppService.DeleteAllAsync(Filter);
            }
            else
            {
                await FundingMethodsAppService.DeleteByIdsAsync(SelectedFundingMethods.Select(x => x.Id).ToList());
            }

            SelectedFundingMethods.Clear();
            AllFundingMethodsSelected = false;

            await GetFundingMethodsAsync();
        }


    }
}
