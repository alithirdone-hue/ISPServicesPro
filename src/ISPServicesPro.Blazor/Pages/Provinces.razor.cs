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
using ISPServicesPro.Provinces;
using ISPServicesPro.Permissions;
using ISPServicesPro.Shared;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Volo.Abp;
using Volo.Abp.Content;



namespace ISPServicesPro.Blazor.Pages
{
    public partial class Provinces
    {
        
        
            
        
            
        protected List<Volo.Abp.BlazoriseUI.BreadcrumbItem> BreadcrumbItems = new List<Volo.Abp.BlazoriseUI.BreadcrumbItem>();
        protected PageToolbar Toolbar {get;} = new PageToolbar();
        protected bool ShowAdvancedFilters { get; set; }
        private IReadOnlyList<ProvinceDto> ProvinceList { get; set; }
        private int PageSize { get; } = LimitedResultRequestDto.DefaultMaxResultCount;
        private int CurrentPage { get; set; } = 1;
        private string CurrentSorting { get; set; } = string.Empty;
        private int TotalCount { get; set; }
        private bool CanCreateProvince { get; set; }
        private bool CanEditProvince { get; set; }
        private bool CanDeleteProvince { get; set; }
        private ProvinceCreateDto NewProvince { get; set; }
        private Validations NewProvinceValidations { get; set; } = new();
        private ProvinceUpdateDto EditingProvince { get; set; }
        private Validations EditingProvinceValidations { get; set; } = new();
        private Guid EditingProvinceId { get; set; }
        private Modal CreateProvinceModal { get; set; } = new();
        private Modal EditProvinceModal { get; set; } = new();
        private GetProvincesInput Filter { get; set; }
        private DataGridEntityActionsColumn<ProvinceDto> EntityActionsColumn { get; set; } = new();
        protected string SelectedCreateTab = "province-create-tab";
        protected string SelectedEditTab = "province-edit-tab";
        private ProvinceDto? SelectedProvince;
        
        
        
        
        
        private List<ProvinceDto> SelectedProvinces { get; set; } = new();
        private bool AllProvincesSelected { get; set; }
        
        public Provinces()
        {
            NewProvince = new ProvinceCreateDto();
            EditingProvince = new ProvinceUpdateDto();
            Filter = new GetProvincesInput
            {
                MaxResultCount = PageSize,
                SkipCount = (CurrentPage - 1) * PageSize,
                Sorting = CurrentSorting
            };
            ProvinceList = new List<ProvinceDto>();
            
            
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
            BreadcrumbItems.Add(new Volo.Abp.BlazoriseUI.BreadcrumbItem(L["Provinces"]));
            return ValueTask.CompletedTask;
        }

        protected virtual ValueTask SetToolbarItemsAsync()
        {
            Toolbar.AddButton(L["ExportToExcel"], async () =>{ await DownloadAsExcelAsync(); }, IconName.Download);
            
            Toolbar.AddButton(L["NewProvince"], async () =>
            {
                await OpenCreateProvinceModalAsync();
            }, IconName.Add, requiredPolicyName: ISPServicesProPermissions.Provinces.Create);

            return ValueTask.CompletedTask;
        }

        private async Task SetPermissionsAsync()
        {
            CanCreateProvince = await AuthorizationService
                .IsGrantedAsync(ISPServicesProPermissions.Provinces.Create);
            CanEditProvince = await AuthorizationService
                            .IsGrantedAsync(ISPServicesProPermissions.Provinces.Edit);
            CanDeleteProvince = await AuthorizationService
                            .IsGrantedAsync(ISPServicesProPermissions.Provinces.Delete);
                            
                            
        }

        private async Task GetProvincesAsync()
        {
            Filter.MaxResultCount = PageSize;
            Filter.SkipCount = (CurrentPage - 1) * PageSize;
            Filter.Sorting = CurrentSorting;

            var result = await ProvincesAppService.GetListAsync(Filter);
            ProvinceList = result.Items;
            TotalCount = (int)result.TotalCount;
            
            await ClearSelection();
        }

        protected virtual async Task SearchAsync()
        {
            CurrentPage = 1;
            await GetProvincesAsync();
            await InvokeAsync(StateHasChanged);
        }

        private async Task DownloadAsExcelAsync()
        {
            var token = (await ProvincesAppService.GetDownloadTokenAsync()).Token;
            var remoteService = await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("ISPServicesPro") ?? await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("Default");
            var culture = CultureInfo.CurrentUICulture.Name ?? CultureInfo.CurrentCulture.Name;
            if(!culture.IsNullOrEmpty())
            {
                culture = "&culture=" + culture;
            }
            await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("Default");
            NavigationManager.NavigateTo($"{remoteService?.BaseUrl.EnsureEndsWith('/') ?? string.Empty}api/app/provinces/as-excel-file?DownloadToken={token}&FilterText={HttpUtility.UrlEncode(Filter.FilterText)}{culture}&Name={HttpUtility.UrlEncode(Filter.Name)}&OrderMin={Filter.OrderMin}&OrderMax={Filter.OrderMax}&IsActive={Filter.IsActive}", forceLoad: true);
        }

        private async Task OnDataGridReadAsync(DataGridReadDataEventArgs<ProvinceDto> e)
        {
            CurrentSorting = e.Columns
                .Where(c => c.SortDirection != SortDirection.Default)
                .Select(c => c.Field + (c.SortDirection == SortDirection.Descending ? " DESC" : ""))
                .JoinAsString(",");
            CurrentPage = e.Page;
            await GetProvincesAsync();
            await InvokeAsync(StateHasChanged);
        }

        private async Task OpenCreateProvinceModalAsync()
        {
            NewProvince = new ProvinceCreateDto{
                
                
            };

            SelectedCreateTab = "province-create-tab";
            
            
            await NewProvinceValidations.ClearAll();
            await CreateProvinceModal.Show();
        }

        private async Task CloseCreateProvinceModalAsync()
        {
            NewProvince = new ProvinceCreateDto{
                
                
            };
            await CreateProvinceModal.Hide();
        }

        private async Task OpenEditProvinceModalAsync(ProvinceDto input)
        {
            SelectedEditTab = "province-edit-tab";
            
            
            var province = await ProvincesAppService.GetAsync(input.Id);
            
            EditingProvinceId = province.Id;
            EditingProvince = ObjectMapper.Map<ProvinceDto, ProvinceUpdateDto>(province);
            
            await EditingProvinceValidations.ClearAll();
            await EditProvinceModal.Show();
        }

        private async Task DeleteProvinceAsync(ProvinceDto input)
        {
            await ProvincesAppService.DeleteAsync(input.Id);
            await GetProvincesAsync();
        }

        private async Task CreateProvinceAsync()
        {
            try
            {
                if (await NewProvinceValidations.ValidateAll() == false)
                {
                    return;
                }

                await ProvincesAppService.CreateAsync(NewProvince);
                await GetProvincesAsync();
                await CloseCreateProvinceModalAsync();
            }
            catch (Exception ex)
            {
                await HandleErrorAsync(ex);
            }
        }

        private async Task CloseEditProvinceModalAsync()
        {
            await EditProvinceModal.Hide();
        }

        private async Task UpdateProvinceAsync()
        {
            try
            {
                if (await EditingProvinceValidations.ValidateAll() == false)
                {
                    return;
                }

                await ProvincesAppService.UpdateAsync(EditingProvinceId, EditingProvince);
                await GetProvincesAsync();
                await EditProvinceModal.Hide();                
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
            AllProvincesSelected = true;
            
            return Task.CompletedTask;
        }

        private Task ClearSelection()
        {
            AllProvincesSelected = false;
            SelectedProvinces.Clear();
            
            return Task.CompletedTask;
        }

        private Task SelectedProvinceRowsChanged()
        {
            if (SelectedProvinces.Count != PageSize)
            {
                AllProvincesSelected = false;
            }
            
            return Task.CompletedTask;
        }

        private async Task DeleteSelectedProvincesAsync()
        {
            var message = AllProvincesSelected ? L["DeleteAllRecords"].Value : L["DeleteSelectedRecords", SelectedProvinces.Count].Value;
            
            if (!await UiMessageService.Confirm(message))
            {
                return;
            }

            if (AllProvincesSelected)
            {
                await ProvincesAppService.DeleteAllAsync(Filter);
            }
            else
            {
                await ProvincesAppService.DeleteByIdsAsync(SelectedProvinces.Select(x => x.Id).ToList());
            }

            SelectedProvinces.Clear();
            AllProvincesSelected = false;

            await GetProvincesAsync();
        }


    }
}
