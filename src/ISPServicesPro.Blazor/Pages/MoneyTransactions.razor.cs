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
using ISPServicesPro.MoneyTransactions;
using ISPServicesPro.Permissions;
using ISPServicesPro.Shared;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Volo.Abp;
using Volo.Abp.Content;



namespace ISPServicesPro.Blazor.Pages
{
    public partial class MoneyTransactions
    {
        
        
            
        
            
        protected List<Volo.Abp.BlazoriseUI.BreadcrumbItem> BreadcrumbItems = new List<Volo.Abp.BlazoriseUI.BreadcrumbItem>();
        protected PageToolbar Toolbar {get;} = new PageToolbar();
        protected bool ShowAdvancedFilters { get; set; }
        private IReadOnlyList<MoneyTransactionWithNavigationPropertiesDto> MoneyTransactionList { get; set; }
        private int PageSize { get; } = LimitedResultRequestDto.DefaultMaxResultCount;
        private int CurrentPage { get; set; } = 1;
        private string CurrentSorting { get; set; } = string.Empty;
        private int TotalCount { get; set; }
        private bool CanCreateMoneyTransaction { get; set; }
        private bool CanEditMoneyTransaction { get; set; }
        private bool CanDeleteMoneyTransaction { get; set; }
        private MoneyTransactionCreateDto NewMoneyTransaction { get; set; }
        private Validations NewMoneyTransactionValidations { get; set; } = new();
        private MoneyTransactionUpdateDto EditingMoneyTransaction { get; set; }
        private Validations EditingMoneyTransactionValidations { get; set; } = new();
        private Guid EditingMoneyTransactionId { get; set; }
        private Modal CreateMoneyTransactionModal { get; set; } = new();
        private Modal EditMoneyTransactionModal { get; set; } = new();
        private GetMoneyTransactionsInput Filter { get; set; }
        private DataGridEntityActionsColumn<MoneyTransactionWithNavigationPropertiesDto> EntityActionsColumn { get; set; } = new();
        protected string SelectedCreateTab = "moneyTransaction-create-tab";
        protected string SelectedEditTab = "moneyTransaction-edit-tab";
        private MoneyTransactionWithNavigationPropertiesDto? SelectedMoneyTransaction;
        private IReadOnlyList<LookupDto<Guid>> FundingMethodsCollection { get; set; } = new List<LookupDto<Guid>>();
private IReadOnlyList<LookupDto<Guid>> PeopleCollection { get; set; } = new List<LookupDto<Guid>>();

        
        
        
        
        private List<MoneyTransactionWithNavigationPropertiesDto> SelectedMoneyTransactions { get; set; } = new();
        private bool AllMoneyTransactionsSelected { get; set; }
        
        public MoneyTransactions()
        {
            NewMoneyTransaction = new MoneyTransactionCreateDto();
            EditingMoneyTransaction = new MoneyTransactionUpdateDto();
            Filter = new GetMoneyTransactionsInput
            {
                MaxResultCount = PageSize,
                SkipCount = (CurrentPage - 1) * PageSize,
                Sorting = CurrentSorting
            };
            MoneyTransactionList = new List<MoneyTransactionWithNavigationPropertiesDto>();
            
            
        }

        protected override async Task OnInitializedAsync()
        {
            await SetPermissionsAsync();
            await GetFundingMethodCollectionLookupAsync();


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
            BreadcrumbItems.Add(new Volo.Abp.BlazoriseUI.BreadcrumbItem(L["MoneyTransactions"]));
            return ValueTask.CompletedTask;
        }

        protected virtual ValueTask SetToolbarItemsAsync()
        {
            Toolbar.AddButton(L["ExportToExcel"], async () =>{ await DownloadAsExcelAsync(); }, IconName.Download);
            
            Toolbar.AddButton(L["NewMoneyTransaction"], async () =>
            {
                await OpenCreateMoneyTransactionModalAsync();
            }, IconName.Add, requiredPolicyName: ISPServicesProPermissions.MoneyTransactions.Create);

            return ValueTask.CompletedTask;
        }

        private async Task SetPermissionsAsync()
        {
            CanCreateMoneyTransaction = await AuthorizationService
                .IsGrantedAsync(ISPServicesProPermissions.MoneyTransactions.Create);
            CanEditMoneyTransaction = await AuthorizationService
                            .IsGrantedAsync(ISPServicesProPermissions.MoneyTransactions.Edit);
            CanDeleteMoneyTransaction = await AuthorizationService
                            .IsGrantedAsync(ISPServicesProPermissions.MoneyTransactions.Delete);
                            
                            
        }

        private async Task GetMoneyTransactionsAsync()
        {
            Filter.MaxResultCount = PageSize;
            Filter.SkipCount = (CurrentPage - 1) * PageSize;
            Filter.Sorting = CurrentSorting;

            var result = await MoneyTransactionsAppService.GetListAsync(Filter);
            MoneyTransactionList = result.Items;
            TotalCount = (int)result.TotalCount;
            
            await ClearSelection();
        }

        protected virtual async Task SearchAsync()
        {
            CurrentPage = 1;
            await GetMoneyTransactionsAsync();
            await InvokeAsync(StateHasChanged);
        }

        private async Task DownloadAsExcelAsync()
        {
            var token = (await MoneyTransactionsAppService.GetDownloadTokenAsync()).Token;
            var remoteService = await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("ISPServicesPro") ?? await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("Default");
            var culture = CultureInfo.CurrentUICulture.Name ?? CultureInfo.CurrentCulture.Name;
            if(!culture.IsNullOrEmpty())
            {
                culture = "&culture=" + culture;
            }
            await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("Default");
            NavigationManager.NavigateTo($"{remoteService?.BaseUrl.EnsureEndsWith('/') ?? string.Empty}api/app/money-transactions/as-excel-file?DownloadToken={token}&FilterText={HttpUtility.UrlEncode(Filter.FilterText)}{culture}&ValueMin={Filter.ValueMin}&ValueMax={Filter.ValueMax}&CreditBeforeMin={Filter.CreditBeforeMin}&CreditBeforeMax={Filter.CreditBeforeMax}&CreditAfterMin={Filter.CreditAfterMin}&CreditAfterMax={Filter.CreditAfterMax}&Notes={HttpUtility.UrlEncode(Filter.Notes)}&SmsStatus={Filter.SmsStatus}&Msg={HttpUtility.UrlEncode(Filter.Msg)}&FundingMethodId={Filter.FundingMethodId}&PersonId={Filter.PersonId}", forceLoad: true);
        }

        private async Task OnDataGridReadAsync(DataGridReadDataEventArgs<MoneyTransactionWithNavigationPropertiesDto> e)
        {
            CurrentSorting = e.Columns
                .Where(c => c.SortDirection != SortDirection.Default)
                .Select(c => c.Field + (c.SortDirection == SortDirection.Descending ? " DESC" : ""))
                .JoinAsString(",");
            CurrentPage = e.Page;
            await GetMoneyTransactionsAsync();
            await InvokeAsync(StateHasChanged);
        }

        private async Task OpenCreateMoneyTransactionModalAsync()
        {
            NewMoneyTransaction = new MoneyTransactionCreateDto{
                
                FundingMethodId = FundingMethodsCollection.Select(i=>i.Id).FirstOrDefault(),
PersonId = PeopleCollection.Select(i=>i.Id).FirstOrDefault(),

            };

            SelectedCreateTab = "moneyTransaction-create-tab";
            
            
            await NewMoneyTransactionValidations.ClearAll();
            await CreateMoneyTransactionModal.Show();
        }

        private async Task CloseCreateMoneyTransactionModalAsync()
        {
            NewMoneyTransaction = new MoneyTransactionCreateDto{
                
                FundingMethodId = FundingMethodsCollection.Select(i=>i.Id).FirstOrDefault(),
PersonId = PeopleCollection.Select(i=>i.Id).FirstOrDefault(),

            };
            await CreateMoneyTransactionModal.Hide();
        }

        private async Task OpenEditMoneyTransactionModalAsync(MoneyTransactionWithNavigationPropertiesDto input)
        {
            SelectedEditTab = "moneyTransaction-edit-tab";
            
            
            var moneyTransaction = await MoneyTransactionsAppService.GetWithNavigationPropertiesAsync(input.MoneyTransaction.Id);
            
            EditingMoneyTransactionId = moneyTransaction.MoneyTransaction.Id;
            EditingMoneyTransaction = ObjectMapper.Map<MoneyTransactionDto, MoneyTransactionUpdateDto>(moneyTransaction.MoneyTransaction);
            
            await EditingMoneyTransactionValidations.ClearAll();
            await EditMoneyTransactionModal.Show();
        }

        private async Task DeleteMoneyTransactionAsync(MoneyTransactionWithNavigationPropertiesDto input)
        {
            await MoneyTransactionsAppService.DeleteAsync(input.MoneyTransaction.Id);
            await GetMoneyTransactionsAsync();
        }

        private async Task CreateMoneyTransactionAsync()
        {
            try
            {
                if (await NewMoneyTransactionValidations.ValidateAll() == false)
                {
                    return;
                }

                await MoneyTransactionsAppService.CreateAsync(NewMoneyTransaction);
                await GetMoneyTransactionsAsync();
                await CloseCreateMoneyTransactionModalAsync();
            }
            catch (Exception ex)
            {
                await HandleErrorAsync(ex);
            }
        }

        private async Task CloseEditMoneyTransactionModalAsync()
        {
            await EditMoneyTransactionModal.Hide();
        }

        private async Task UpdateMoneyTransactionAsync()
        {
            try
            {
                if (await EditingMoneyTransactionValidations.ValidateAll() == false)
                {
                    return;
                }

                await MoneyTransactionsAppService.UpdateAsync(EditingMoneyTransactionId, EditingMoneyTransaction);
                await GetMoneyTransactionsAsync();
                await EditMoneyTransactionModal.Hide();                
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
        protected virtual async Task OnCreditBeforeMinChangedAsync(double? creditBeforeMin)
        {
            Filter.CreditBeforeMin = creditBeforeMin;
            await SearchAsync();
        }
        protected virtual async Task OnCreditBeforeMaxChangedAsync(double? creditBeforeMax)
        {
            Filter.CreditBeforeMax = creditBeforeMax;
            await SearchAsync();
        }
        protected virtual async Task OnCreditAfterMinChangedAsync(double? creditAfterMin)
        {
            Filter.CreditAfterMin = creditAfterMin;
            await SearchAsync();
        }
        protected virtual async Task OnCreditAfterMaxChangedAsync(double? creditAfterMax)
        {
            Filter.CreditAfterMax = creditAfterMax;
            await SearchAsync();
        }
        protected virtual async Task OnNotesChangedAsync(string? notes)
        {
            Filter.Notes = notes;
            await SearchAsync();
        }
        protected virtual async Task OnSmsStatusChangedAsync(bool? smsStatus)
        {
            Filter.SmsStatus = smsStatus;
            await SearchAsync();
        }
        protected virtual async Task OnMsgChangedAsync(string? msg)
        {
            Filter.Msg = msg;
            await SearchAsync();
        }
        protected virtual async Task OnFundingMethodIdChangedAsync(Guid? fundingMethodId)
        {
            Filter.FundingMethodId = fundingMethodId;
            await SearchAsync();
        }
        protected virtual async Task OnPersonIdChangedAsync(Guid? personId)
        {
            Filter.PersonId = personId;
            await SearchAsync();
        }
        

        private async Task GetFundingMethodCollectionLookupAsync(string? newValue = null)
        {
            FundingMethodsCollection = (await MoneyTransactionsAppService.GetFundingMethodLookupAsync(new LookupRequestDto { Filter = newValue })).Items;
        }

        private async Task GetPersonCollectionLookupAsync(string? newValue = null)
        {
            PeopleCollection = (await MoneyTransactionsAppService.GetPersonLookupAsync(new LookupRequestDto { Filter = newValue })).Items;
        }





        private Task SelectAllItems()
        {
            AllMoneyTransactionsSelected = true;
            
            return Task.CompletedTask;
        }

        private Task ClearSelection()
        {
            AllMoneyTransactionsSelected = false;
            SelectedMoneyTransactions.Clear();
            
            return Task.CompletedTask;
        }

        private Task SelectedMoneyTransactionRowsChanged()
        {
            if (SelectedMoneyTransactions.Count != PageSize)
            {
                AllMoneyTransactionsSelected = false;
            }
            
            return Task.CompletedTask;
        }

        private async Task DeleteSelectedMoneyTransactionsAsync()
        {
            var message = AllMoneyTransactionsSelected ? L["DeleteAllRecords"].Value : L["DeleteSelectedRecords", SelectedMoneyTransactions.Count].Value;
            
            if (!await UiMessageService.Confirm(message))
            {
                return;
            }

            if (AllMoneyTransactionsSelected)
            {
                await MoneyTransactionsAppService.DeleteAllAsync(Filter);
            }
            else
            {
                await MoneyTransactionsAppService.DeleteByIdsAsync(SelectedMoneyTransactions.Select(x => x.MoneyTransaction.Id).ToList());
            }

            SelectedMoneyTransactions.Clear();
            AllMoneyTransactionsSelected = false;

            await GetMoneyTransactionsAsync();
        }


    }
}
