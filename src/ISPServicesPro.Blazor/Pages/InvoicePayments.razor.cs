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
using ISPServicesPro.InvoicePayments;
using ISPServicesPro.Permissions;
using ISPServicesPro.Shared;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Volo.Abp;
using Volo.Abp.Content;



namespace ISPServicesPro.Blazor.Pages
{
    public partial class InvoicePayments
    {
        
        
            
        
            
        protected List<Volo.Abp.BlazoriseUI.BreadcrumbItem> BreadcrumbItems = new List<Volo.Abp.BlazoriseUI.BreadcrumbItem>();
        protected PageToolbar Toolbar {get;} = new PageToolbar();
        protected bool ShowAdvancedFilters { get; set; }
        private IReadOnlyList<InvoicePaymentWithNavigationPropertiesDto> InvoicePaymentList { get; set; }
        private int PageSize { get; } = LimitedResultRequestDto.DefaultMaxResultCount;
        private int CurrentPage { get; set; } = 1;
        private string CurrentSorting { get; set; } = string.Empty;
        private int TotalCount { get; set; }
        private bool CanCreateInvoicePayment { get; set; }
        private bool CanEditInvoicePayment { get; set; }
        private bool CanDeleteInvoicePayment { get; set; }
        private InvoicePaymentCreateDto NewInvoicePayment { get; set; }
        private Validations NewInvoicePaymentValidations { get; set; } = new();
        private InvoicePaymentUpdateDto EditingInvoicePayment { get; set; }
        private Validations EditingInvoicePaymentValidations { get; set; } = new();
        private Guid EditingInvoicePaymentId { get; set; }
        private Modal CreateInvoicePaymentModal { get; set; } = new();
        private Modal EditInvoicePaymentModal { get; set; } = new();
        private GetInvoicePaymentsInput Filter { get; set; }
        private DataGridEntityActionsColumn<InvoicePaymentWithNavigationPropertiesDto> EntityActionsColumn { get; set; } = new();
        protected string SelectedCreateTab = "invoicePayment-create-tab";
        protected string SelectedEditTab = "invoicePayment-edit-tab";
        private InvoicePaymentWithNavigationPropertiesDto? SelectedInvoicePayment;
        private IReadOnlyList<LookupDto<Guid>> PeopleCollection { get; set; } = new List<LookupDto<Guid>>();
private IReadOnlyList<LookupDto<Guid>> MoneyTransactionsCollection { get; set; } = new List<LookupDto<Guid>>();

        
        
        
        
        private List<InvoicePaymentWithNavigationPropertiesDto> SelectedInvoicePayments { get; set; } = new();
        private bool AllInvoicePaymentsSelected { get; set; }
        
        public InvoicePayments()
        {
            NewInvoicePayment = new InvoicePaymentCreateDto();
            EditingInvoicePayment = new InvoicePaymentUpdateDto();
            Filter = new GetInvoicePaymentsInput
            {
                MaxResultCount = PageSize,
                SkipCount = (CurrentPage - 1) * PageSize,
                Sorting = CurrentSorting
            };
            InvoicePaymentList = new List<InvoicePaymentWithNavigationPropertiesDto>();
            
            
        }

        protected override async Task OnInitializedAsync()
        {
            await SetPermissionsAsync();
            await GetPersonCollectionLookupAsync();


            await GetMoneyTransactionCollectionLookupAsync();


            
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
            BreadcrumbItems.Add(new Volo.Abp.BlazoriseUI.BreadcrumbItem(L["InvoicePayments"]));
            return ValueTask.CompletedTask;
        }

        protected virtual ValueTask SetToolbarItemsAsync()
        {
            Toolbar.AddButton(L["ExportToExcel"], async () =>{ await DownloadAsExcelAsync(); }, IconName.Download);
            
            Toolbar.AddButton(L["NewInvoicePayment"], async () =>
            {
                await OpenCreateInvoicePaymentModalAsync();
            }, IconName.Add, requiredPolicyName: ISPServicesProPermissions.InvoicePayments.Create);

            return ValueTask.CompletedTask;
        }

        private async Task SetPermissionsAsync()
        {
            CanCreateInvoicePayment = await AuthorizationService
                .IsGrantedAsync(ISPServicesProPermissions.InvoicePayments.Create);
            CanEditInvoicePayment = await AuthorizationService
                            .IsGrantedAsync(ISPServicesProPermissions.InvoicePayments.Edit);
            CanDeleteInvoicePayment = await AuthorizationService
                            .IsGrantedAsync(ISPServicesProPermissions.InvoicePayments.Delete);
                            
                            
        }

        private async Task GetInvoicePaymentsAsync()
        {
            Filter.MaxResultCount = PageSize;
            Filter.SkipCount = (CurrentPage - 1) * PageSize;
            Filter.Sorting = CurrentSorting;

            var result = await InvoicePaymentsAppService.GetListAsync(Filter);
            InvoicePaymentList = result.Items;
            TotalCount = (int)result.TotalCount;
            
            await ClearSelection();
        }

        protected virtual async Task SearchAsync()
        {
            CurrentPage = 1;
            await GetInvoicePaymentsAsync();
            await InvokeAsync(StateHasChanged);
        }

        private async Task DownloadAsExcelAsync()
        {
            var token = (await InvoicePaymentsAppService.GetDownloadTokenAsync()).Token;
            var remoteService = await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("ISPServicesPro") ?? await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("Default");
            var culture = CultureInfo.CurrentUICulture.Name ?? CultureInfo.CurrentCulture.Name;
            if(!culture.IsNullOrEmpty())
            {
                culture = "&culture=" + culture;
            }
            await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("Default");
            NavigationManager.NavigateTo($"{remoteService?.BaseUrl.EnsureEndsWith('/') ?? string.Empty}api/app/invoice-payments/as-excel-file?DownloadToken={token}&FilterText={HttpUtility.UrlEncode(Filter.FilterText)}{culture}&PhoneNumberPaidFor={HttpUtility.UrlEncode(Filter.PhoneNumberPaidFor)}&SubscriberMobile={HttpUtility.UrlEncode(Filter.SubscriberMobile)}&ValueMin={Filter.ValueMin}&ValueMax={Filter.ValueMax}&Notes={HttpUtility.UrlEncode(Filter.Notes)}&PersonId={Filter.PersonId}&MoneyTransactionId={Filter.MoneyTransactionId}", forceLoad: true);
        }

        private async Task OnDataGridReadAsync(DataGridReadDataEventArgs<InvoicePaymentWithNavigationPropertiesDto> e)
        {
            CurrentSorting = e.Columns
                .Where(c => c.SortDirection != SortDirection.Default)
                .Select(c => c.Field + (c.SortDirection == SortDirection.Descending ? " DESC" : ""))
                .JoinAsString(",");
            CurrentPage = e.Page;
            await GetInvoicePaymentsAsync();
            await InvokeAsync(StateHasChanged);
        }

        private async Task OpenCreateInvoicePaymentModalAsync()
        {
            NewInvoicePayment = new InvoicePaymentCreateDto{
                
                PersonId = PeopleCollection.Select(i=>i.Id).FirstOrDefault(),
MoneyTransactionId = MoneyTransactionsCollection.Select(i=>i.Id).FirstOrDefault(),

            };

            SelectedCreateTab = "invoicePayment-create-tab";
            
            
            await NewInvoicePaymentValidations.ClearAll();
            await CreateInvoicePaymentModal.Show();
        }

        private async Task CloseCreateInvoicePaymentModalAsync()
        {
            NewInvoicePayment = new InvoicePaymentCreateDto{
                
                PersonId = PeopleCollection.Select(i=>i.Id).FirstOrDefault(),
MoneyTransactionId = MoneyTransactionsCollection.Select(i=>i.Id).FirstOrDefault(),

            };
            await CreateInvoicePaymentModal.Hide();
        }

        private async Task OpenEditInvoicePaymentModalAsync(InvoicePaymentWithNavigationPropertiesDto input)
        {
            SelectedEditTab = "invoicePayment-edit-tab";
            
            
            var invoicePayment = await InvoicePaymentsAppService.GetWithNavigationPropertiesAsync(input.InvoicePayment.Id);
            
            EditingInvoicePaymentId = invoicePayment.InvoicePayment.Id;
            EditingInvoicePayment = ObjectMapper.Map<InvoicePaymentDto, InvoicePaymentUpdateDto>(invoicePayment.InvoicePayment);
            
            await EditingInvoicePaymentValidations.ClearAll();
            await EditInvoicePaymentModal.Show();
        }

        private async Task DeleteInvoicePaymentAsync(InvoicePaymentWithNavigationPropertiesDto input)
        {
            await InvoicePaymentsAppService.DeleteAsync(input.InvoicePayment.Id);
            await GetInvoicePaymentsAsync();
        }

        private async Task CreateInvoicePaymentAsync()
        {
            try
            {
                if (await NewInvoicePaymentValidations.ValidateAll() == false)
                {
                    return;
                }

                await InvoicePaymentsAppService.CreateAsync(NewInvoicePayment);
                await GetInvoicePaymentsAsync();
                await CloseCreateInvoicePaymentModalAsync();
            }
            catch (Exception ex)
            {
                await HandleErrorAsync(ex);
            }
        }

        private async Task CloseEditInvoicePaymentModalAsync()
        {
            await EditInvoicePaymentModal.Hide();
        }

        private async Task UpdateInvoicePaymentAsync()
        {
            try
            {
                if (await EditingInvoicePaymentValidations.ValidateAll() == false)
                {
                    return;
                }

                await InvoicePaymentsAppService.UpdateAsync(EditingInvoicePaymentId, EditingInvoicePayment);
                await GetInvoicePaymentsAsync();
                await EditInvoicePaymentModal.Hide();                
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









        protected virtual async Task OnPhoneNumberPaidForChangedAsync(string? phoneNumberPaidFor)
        {
            Filter.PhoneNumberPaidFor = phoneNumberPaidFor;
            await SearchAsync();
        }
        protected virtual async Task OnSubscriberMobileChangedAsync(string? subscriberMobile)
        {
            Filter.SubscriberMobile = subscriberMobile;
            await SearchAsync();
        }
        protected virtual async Task OnValueMinChangedAsync(double? valueMin)
        {
            Filter.ValueMin = valueMin;
            await SearchAsync();
        }
        protected virtual async Task OnValueMaxChangedAsync(double? valueMax)
        {
            Filter.ValueMax = valueMax;
            await SearchAsync();
        }
        protected virtual async Task OnNotesChangedAsync(string? notes)
        {
            Filter.Notes = notes;
            await SearchAsync();
        }
        protected virtual async Task OnPersonIdChangedAsync(Guid? personId)
        {
            Filter.PersonId = personId;
            await SearchAsync();
        }
        protected virtual async Task OnMoneyTransactionIdChangedAsync(Guid? moneyTransactionId)
        {
            Filter.MoneyTransactionId = moneyTransactionId;
            await SearchAsync();
        }
        

        private async Task GetPersonCollectionLookupAsync(string? newValue = null)
        {
            PeopleCollection = (await InvoicePaymentsAppService.GetPersonLookupAsync(new LookupRequestDto { Filter = newValue })).Items;
        }

        private async Task GetMoneyTransactionCollectionLookupAsync(string? newValue = null)
        {
            MoneyTransactionsCollection = (await InvoicePaymentsAppService.GetMoneyTransactionLookupAsync(new LookupRequestDto { Filter = newValue })).Items;
        }





        private Task SelectAllItems()
        {
            AllInvoicePaymentsSelected = true;
            
            return Task.CompletedTask;
        }

        private Task ClearSelection()
        {
            AllInvoicePaymentsSelected = false;
            SelectedInvoicePayments.Clear();
            
            return Task.CompletedTask;
        }

        private Task SelectedInvoicePaymentRowsChanged()
        {
            if (SelectedInvoicePayments.Count != PageSize)
            {
                AllInvoicePaymentsSelected = false;
            }
            
            return Task.CompletedTask;
        }

        private async Task DeleteSelectedInvoicePaymentsAsync()
        {
            var message = AllInvoicePaymentsSelected ? L["DeleteAllRecords"].Value : L["DeleteSelectedRecords", SelectedInvoicePayments.Count].Value;
            
            if (!await UiMessageService.Confirm(message))
            {
                return;
            }

            if (AllInvoicePaymentsSelected)
            {
                await InvoicePaymentsAppService.DeleteAllAsync(Filter);
            }
            else
            {
                await InvoicePaymentsAppService.DeleteByIdsAsync(SelectedInvoicePayments.Select(x => x.InvoicePayment.Id).ToList());
            }

            SelectedInvoicePayments.Clear();
            AllInvoicePaymentsSelected = false;

            await GetInvoicePaymentsAsync();
        }


    }
}
