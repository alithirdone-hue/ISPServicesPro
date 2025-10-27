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
using ISPServicesPro.BankPayments;
using ISPServicesPro.Permissions;
using ISPServicesPro.Shared;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Volo.Abp;
using Volo.Abp.Content;



namespace ISPServicesPro.Blazor.Pages
{
    public partial class BankPayments
    {
        
        
            
        
            
        protected List<Volo.Abp.BlazoriseUI.BreadcrumbItem> BreadcrumbItems = new List<Volo.Abp.BlazoriseUI.BreadcrumbItem>();
        protected PageToolbar Toolbar {get;} = new PageToolbar();
        protected bool ShowAdvancedFilters { get; set; }
        private IReadOnlyList<BankPaymentWithNavigationPropertiesDto> BankPaymentList { get; set; }
        private int PageSize { get; } = LimitedResultRequestDto.DefaultMaxResultCount;
        private int CurrentPage { get; set; } = 1;
        private string CurrentSorting { get; set; } = string.Empty;
        private int TotalCount { get; set; }
        private bool CanCreateBankPayment { get; set; }
        private bool CanEditBankPayment { get; set; }
        private bool CanDeleteBankPayment { get; set; }
        private BankPaymentCreateDto NewBankPayment { get; set; }
        private Validations NewBankPaymentValidations { get; set; } = new();
        private BankPaymentUpdateDto EditingBankPayment { get; set; }
        private Validations EditingBankPaymentValidations { get; set; } = new();
        private Guid EditingBankPaymentId { get; set; }
        private Modal CreateBankPaymentModal { get; set; } = new();
        private Modal EditBankPaymentModal { get; set; } = new();
        private GetBankPaymentsInput Filter { get; set; }
        private DataGridEntityActionsColumn<BankPaymentWithNavigationPropertiesDto> EntityActionsColumn { get; set; } = new();
        protected string SelectedCreateTab = "bankPayment-create-tab";
        protected string SelectedEditTab = "bankPayment-edit-tab";
        private BankPaymentWithNavigationPropertiesDto? SelectedBankPayment;
        private IReadOnlyList<LookupDto<Guid>> BankBranchesCollection { get; set; } = new List<LookupDto<Guid>>();
private IReadOnlyList<LookupDto<Guid>> PeopleCollection { get; set; } = new List<LookupDto<Guid>>();

        
        
        
        
        private List<BankPaymentWithNavigationPropertiesDto> SelectedBankPayments { get; set; } = new();
        private bool AllBankPaymentsSelected { get; set; }
        
        public BankPayments()
        {
            NewBankPayment = new BankPaymentCreateDto();
            EditingBankPayment = new BankPaymentUpdateDto();
            Filter = new GetBankPaymentsInput
            {
                MaxResultCount = PageSize,
                SkipCount = (CurrentPage - 1) * PageSize,
                Sorting = CurrentSorting
            };
            BankPaymentList = new List<BankPaymentWithNavigationPropertiesDto>();
            
            
        }

        protected override async Task OnInitializedAsync()
        {
            await SetPermissionsAsync();
            await GetBankBranchCollectionLookupAsync();


            await GetPersonCollectionLookupAsync();


            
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
            BreadcrumbItems.Add(new Volo.Abp.BlazoriseUI.BreadcrumbItem(L["BankPayments"]));
            return ValueTask.CompletedTask;
        }

        protected virtual ValueTask SetToolbarItemsAsync()
        {
            Toolbar.AddButton(L["ExportToExcel"], async () =>{ await DownloadAsExcelAsync(); }, IconName.Download);
            
            Toolbar.AddButton(L["NewBankPayment"], async () =>
            {
                await OpenCreateBankPaymentModalAsync();
            }, IconName.Add, requiredPolicyName: ISPServicesProPermissions.BankPayments.Create);

            return ValueTask.CompletedTask;
        }

        private async Task SetPermissionsAsync()
        {
            CanCreateBankPayment = await AuthorizationService
                .IsGrantedAsync(ISPServicesProPermissions.BankPayments.Create);
            CanEditBankPayment = await AuthorizationService
                            .IsGrantedAsync(ISPServicesProPermissions.BankPayments.Edit);
            CanDeleteBankPayment = await AuthorizationService
                            .IsGrantedAsync(ISPServicesProPermissions.BankPayments.Delete);
                            
                            
        }

        private async Task GetBankPaymentsAsync()
        {
            Filter.MaxResultCount = PageSize;
            Filter.SkipCount = (CurrentPage - 1) * PageSize;
            Filter.Sorting = CurrentSorting;

            var result = await BankPaymentsAppService.GetListAsync(Filter);
            BankPaymentList = result.Items;
            TotalCount = (int)result.TotalCount;
            
            await ClearSelection();
        }

        protected virtual async Task SearchAsync()
        {
            CurrentPage = 1;
            await GetBankPaymentsAsync();
            await InvokeAsync(StateHasChanged);
        }

        private async Task DownloadAsExcelAsync()
        {
            var token = (await BankPaymentsAppService.GetDownloadTokenAsync()).Token;
            var remoteService = await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("ISPServicesPro") ?? await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("Default");
            var culture = CultureInfo.CurrentUICulture.Name ?? CultureInfo.CurrentCulture.Name;
            if(!culture.IsNullOrEmpty())
            {
                culture = "&culture=" + culture;
            }
            await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("Default");
            NavigationManager.NavigateTo($"{remoteService?.BaseUrl.EnsureEndsWith('/') ?? string.Empty}api/app/bank-payments/as-excel-file?DownloadToken={token}&FilterText={HttpUtility.UrlEncode(Filter.FilterText)}{culture}&SubscriberMobile={HttpUtility.UrlEncode(Filter.SubscriberMobile)}&PaymentValueMin={Filter.PaymentValueMin}&PaymentValueMax={Filter.PaymentValueMax}&PaymentDateMin={Filter.PaymentDateMin?.ToString("O")}&PaymentDateMax={Filter.PaymentDateMax?.ToString("O")}&Notes={HttpUtility.UrlEncode(Filter.Notes)}&Address={HttpUtility.UrlEncode(Filter.Address)}&NotificationNumber={HttpUtility.UrlEncode(Filter.NotificationNumber)}&BankBranchId={Filter.BankBranchId}&PersonId={Filter.PersonId}", forceLoad: true);
        }

        private async Task OnDataGridReadAsync(DataGridReadDataEventArgs<BankPaymentWithNavigationPropertiesDto> e)
        {
            CurrentSorting = e.Columns
                .Where(c => c.SortDirection != SortDirection.Default)
                .Select(c => c.Field + (c.SortDirection == SortDirection.Descending ? " DESC" : ""))
                .JoinAsString(",");
            CurrentPage = e.Page;
            await GetBankPaymentsAsync();
            await InvokeAsync(StateHasChanged);
        }

        private async Task OpenCreateBankPaymentModalAsync()
        {
            NewBankPayment = new BankPaymentCreateDto{
                PaymentDate = DateTime.Now,

                BankBranchId = BankBranchesCollection.Select(i=>i.Id).FirstOrDefault(),
PersonId = PeopleCollection.Select(i=>i.Id).FirstOrDefault(),

            };

            SelectedCreateTab = "bankPayment-create-tab";
            
            
            await NewBankPaymentValidations.ClearAll();
            await CreateBankPaymentModal.Show();
        }

        private async Task CloseCreateBankPaymentModalAsync()
        {
            NewBankPayment = new BankPaymentCreateDto{
                PaymentDate = DateTime.Now,

                BankBranchId = BankBranchesCollection.Select(i=>i.Id).FirstOrDefault(),
PersonId = PeopleCollection.Select(i=>i.Id).FirstOrDefault(),

            };
            await CreateBankPaymentModal.Hide();
        }

        private async Task OpenEditBankPaymentModalAsync(BankPaymentWithNavigationPropertiesDto input)
        {
            SelectedEditTab = "bankPayment-edit-tab";
            
            
            var bankPayment = await BankPaymentsAppService.GetWithNavigationPropertiesAsync(input.BankPayment.Id);
            
            EditingBankPaymentId = bankPayment.BankPayment.Id;
            EditingBankPayment = ObjectMapper.Map<BankPaymentDto, BankPaymentUpdateDto>(bankPayment.BankPayment);
            
            await EditingBankPaymentValidations.ClearAll();
            await EditBankPaymentModal.Show();
        }

        private async Task DeleteBankPaymentAsync(BankPaymentWithNavigationPropertiesDto input)
        {
            await BankPaymentsAppService.DeleteAsync(input.BankPayment.Id);
            await GetBankPaymentsAsync();
        }

        private async Task CreateBankPaymentAsync()
        {
            try
            {
                if (await NewBankPaymentValidations.ValidateAll() == false)
                {
                    return;
                }

                await BankPaymentsAppService.CreateAsync(NewBankPayment);
                await GetBankPaymentsAsync();
                await CloseCreateBankPaymentModalAsync();
            }
            catch (Exception ex)
            {
                await HandleErrorAsync(ex);
            }
        }

        private async Task CloseEditBankPaymentModalAsync()
        {
            await EditBankPaymentModal.Hide();
        }

        private async Task UpdateBankPaymentAsync()
        {
            try
            {
                if (await EditingBankPaymentValidations.ValidateAll() == false)
                {
                    return;
                }

                await BankPaymentsAppService.UpdateAsync(EditingBankPaymentId, EditingBankPayment);
                await GetBankPaymentsAsync();
                await EditBankPaymentModal.Hide();                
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









        protected virtual async Task OnSubscriberMobileChangedAsync(string? subscriberMobile)
        {
            Filter.SubscriberMobile = subscriberMobile;
            await SearchAsync();
        }
        protected virtual async Task OnPaymentValueMinChangedAsync(double? paymentValueMin)
        {
            Filter.PaymentValueMin = paymentValueMin;
            await SearchAsync();
        }
        protected virtual async Task OnPaymentValueMaxChangedAsync(double? paymentValueMax)
        {
            Filter.PaymentValueMax = paymentValueMax;
            await SearchAsync();
        }
        protected virtual async Task OnPaymentDateMinChangedAsync(DateTime? paymentDateMin)
        {
            Filter.PaymentDateMin = paymentDateMin.HasValue ? paymentDateMin.Value.Date : paymentDateMin;
            await SearchAsync();
        }
        protected virtual async Task OnPaymentDateMaxChangedAsync(DateTime? paymentDateMax)
        {
            Filter.PaymentDateMax = paymentDateMax.HasValue ? paymentDateMax.Value.Date.AddDays(1).AddSeconds(-1) : paymentDateMax;
            await SearchAsync();
        }
        protected virtual async Task OnNotesChangedAsync(string? notes)
        {
            Filter.Notes = notes;
            await SearchAsync();
        }
        protected virtual async Task OnAddressChangedAsync(string? address)
        {
            Filter.Address = address;
            await SearchAsync();
        }
        protected virtual async Task OnNotificationNumberChangedAsync(string? notificationNumber)
        {
            Filter.NotificationNumber = notificationNumber;
            await SearchAsync();
        }
        protected virtual async Task OnBankBranchIdChangedAsync(Guid? bankBranchId)
        {
            Filter.BankBranchId = bankBranchId;
            await SearchAsync();
        }
        protected virtual async Task OnPersonIdChangedAsync(Guid? personId)
        {
            Filter.PersonId = personId;
            await SearchAsync();
        }
        

        private async Task GetBankBranchCollectionLookupAsync(string? newValue = null)
        {
            BankBranchesCollection = (await BankPaymentsAppService.GetBankBranchLookupAsync(new LookupRequestDto { Filter = newValue })).Items;
        }

        private async Task GetPersonCollectionLookupAsync(string? newValue = null)
        {
            PeopleCollection = (await BankPaymentsAppService.GetPersonLookupAsync(new LookupRequestDto { Filter = newValue })).Items;
        }





        private Task SelectAllItems()
        {
            AllBankPaymentsSelected = true;
            
            return Task.CompletedTask;
        }

        private Task ClearSelection()
        {
            AllBankPaymentsSelected = false;
            SelectedBankPayments.Clear();
            
            return Task.CompletedTask;
        }

        private Task SelectedBankPaymentRowsChanged()
        {
            if (SelectedBankPayments.Count != PageSize)
            {
                AllBankPaymentsSelected = false;
            }
            
            return Task.CompletedTask;
        }

        private async Task DeleteSelectedBankPaymentsAsync()
        {
            var message = AllBankPaymentsSelected ? L["DeleteAllRecords"].Value : L["DeleteSelectedRecords", SelectedBankPayments.Count].Value;
            
            if (!await UiMessageService.Confirm(message))
            {
                return;
            }

            if (AllBankPaymentsSelected)
            {
                await BankPaymentsAppService.DeleteAllAsync(Filter);
            }
            else
            {
                await BankPaymentsAppService.DeleteByIdsAsync(SelectedBankPayments.Select(x => x.BankPayment.Id).ToList());
            }

            SelectedBankPayments.Clear();
            AllBankPaymentsSelected = false;

            await GetBankPaymentsAsync();
        }


    }
}
