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
using ISPServicesPro.People;
using ISPServicesPro.Permissions;
using ISPServicesPro.Shared;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Volo.Abp;
using Volo.Abp.Content;



namespace ISPServicesPro.Blazor.Pages
{
    public partial class People
    {
        
        
            
        
            
        protected List<Volo.Abp.BlazoriseUI.BreadcrumbItem> BreadcrumbItems = new List<Volo.Abp.BlazoriseUI.BreadcrumbItem>();
        protected PageToolbar Toolbar {get;} = new PageToolbar();
        protected bool ShowAdvancedFilters { get; set; }
        private IReadOnlyList<PersonWithNavigationPropertiesDto> PersonList { get; set; }
        private int PageSize { get; } = LimitedResultRequestDto.DefaultMaxResultCount;
        private int CurrentPage { get; set; } = 1;
        private string CurrentSorting { get; set; } = string.Empty;
        private int TotalCount { get; set; }
        private bool CanCreatePerson { get; set; }
        private bool CanEditPerson { get; set; }
        private bool CanDeletePerson { get; set; }
        private PersonCreateDto NewPerson { get; set; }
        private Validations NewPersonValidations { get; set; } = new();
        private PersonUpdateDto EditingPerson { get; set; }
        private Validations EditingPersonValidations { get; set; } = new();
        private Guid EditingPersonId { get; set; }
        private Modal CreatePersonModal { get; set; } = new();
        private Modal EditPersonModal { get; set; } = new();
        private GetPeopleInput Filter { get; set; }
        private DataGridEntityActionsColumn<PersonWithNavigationPropertiesDto> EntityActionsColumn { get; set; } = new();
        protected string SelectedCreateTab = "person-create-tab";
        protected string SelectedEditTab = "person-edit-tab";
        private PersonWithNavigationPropertiesDto? SelectedPerson;
        private IReadOnlyList<LookupDto<Guid>> RegionsCollection { get; set; } = new List<LookupDto<Guid>>();
private IReadOnlyList<LookupDto<Guid>> IdentityUsersCollection { get; set; } = new List<LookupDto<Guid>>();
private IReadOnlyList<LookupDto<Guid>> IdentityRolesCollection { get; set; } = new List<LookupDto<Guid>>();

        
        
        
        
        private List<PersonWithNavigationPropertiesDto> SelectedPeople { get; set; } = new();
        private bool AllPeopleSelected { get; set; }
        
        public People()
        {
            NewPerson = new PersonCreateDto();
            EditingPerson = new PersonUpdateDto();
            Filter = new GetPeopleInput
            {
                MaxResultCount = PageSize,
                SkipCount = (CurrentPage - 1) * PageSize,
                Sorting = CurrentSorting
            };
            PersonList = new List<PersonWithNavigationPropertiesDto>();
            
            
        }

        protected override async Task OnInitializedAsync()
        {
            await SetPermissionsAsync();
            await GetRegionCollectionLookupAsync();


            await GetIdentityUserCollectionLookupAsync();


            await GetIdentityRoleCollectionLookupAsync();


            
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
            BreadcrumbItems.Add(new Volo.Abp.BlazoriseUI.BreadcrumbItem(L["People"]));
            return ValueTask.CompletedTask;
        }

        protected virtual ValueTask SetToolbarItemsAsync()
        {
            Toolbar.AddButton(L["ExportToExcel"], async () =>{ await DownloadAsExcelAsync(); }, IconName.Download);
            
            Toolbar.AddButton(L["NewPerson"], async () =>
            {
                await OpenCreatePersonModalAsync();
            }, IconName.Add, requiredPolicyName: ISPServicesProPermissions.People.Create);

            return ValueTask.CompletedTask;
        }

        private async Task SetPermissionsAsync()
        {
            CanCreatePerson = await AuthorizationService
                .IsGrantedAsync(ISPServicesProPermissions.People.Create);
            CanEditPerson = await AuthorizationService
                            .IsGrantedAsync(ISPServicesProPermissions.People.Edit);
            CanDeletePerson = await AuthorizationService
                            .IsGrantedAsync(ISPServicesProPermissions.People.Delete);
                            
                            
        }

        private async Task GetPeopleAsync()
        {
            Filter.MaxResultCount = PageSize;
            Filter.SkipCount = (CurrentPage - 1) * PageSize;
            Filter.Sorting = CurrentSorting;

            var result = await PeopleAppService.GetListAsync(Filter);
            PersonList = result.Items;
            TotalCount = (int)result.TotalCount;
            
            await ClearSelection();
        }

        protected virtual async Task SearchAsync()
        {
            CurrentPage = 1;
            await GetPeopleAsync();
            await InvokeAsync(StateHasChanged);
        }

        private async Task DownloadAsExcelAsync()
        {
            var token = (await PeopleAppService.GetDownloadTokenAsync()).Token;
            var remoteService = await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("ISPServicesPro") ?? await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("Default");
            var culture = CultureInfo.CurrentUICulture.Name ?? CultureInfo.CurrentCulture.Name;
            if(!culture.IsNullOrEmpty())
            {
                culture = "&culture=" + culture;
            }
            await RemoteServiceConfigurationProvider.GetConfigurationOrDefaultOrNullAsync("Default");
            NavigationManager.NavigateTo($"{remoteService?.BaseUrl.EnsureEndsWith('/') ?? string.Empty}api/app/people/as-excel-file?DownloadToken={token}&FilterText={HttpUtility.UrlEncode(Filter.FilterText)}{culture}&UserName={HttpUtility.UrlEncode(Filter.UserName)}&FirstName={HttpUtility.UrlEncode(Filter.FirstName)}&LastName={HttpUtility.UrlEncode(Filter.LastName)}&FullNameArabic={HttpUtility.UrlEncode(Filter.FullNameArabic)}&Mobile={HttpUtility.UrlEncode(Filter.Mobile)}&Phone={HttpUtility.UrlEncode(Filter.Phone)}&BirthDateMin={Filter.BirthDateMin}&BirthDateMax={Filter.BirthDateMax}&MinBalanceMin={Filter.MinBalanceMin}&MinBalanceMax={Filter.MinBalanceMax}&BalanceMin={Filter.BalanceMin}&BalanceMax={Filter.BalanceMax}&Address={HttpUtility.UrlEncode(Filter.Address)}&PosName={HttpUtility.UrlEncode(Filter.PosName)}&IsClosed={Filter.IsClosed}&ClosedDateMin={Filter.ClosedDateMin}&ClosedDateMax={Filter.ClosedDateMax}&OrderMin={Filter.OrderMin}&OrderMax={Filter.OrderMax}&IsActive={Filter.IsActive}&RegionId={Filter.RegionId}&IdentityUserId={Filter.IdentityUserId}&IdentityRoleId={Filter.IdentityRoleId}", forceLoad: true);
        }

        private async Task OnDataGridReadAsync(DataGridReadDataEventArgs<PersonWithNavigationPropertiesDto> e)
        {
            CurrentSorting = e.Columns
                .Where(c => c.SortDirection != SortDirection.Default)
                .Select(c => c.Field + (c.SortDirection == SortDirection.Descending ? " DESC" : ""))
                .JoinAsString(",");
            CurrentPage = e.Page;
            await GetPeopleAsync();
            await InvokeAsync(StateHasChanged);
        }

        private async Task OpenCreatePersonModalAsync()
        {
            NewPerson = new PersonCreateDto{
                BirthDate = DateOnly.FromDateTime(DateTime.Now),
ClosedDate = DateOnly.FromDateTime(DateTime.Now),

                RegionId = RegionsCollection.Select(i=>i.Id).FirstOrDefault(),
IdentityUserId = IdentityUsersCollection.Select(i=>i.Id).FirstOrDefault(),
IdentityRoleId = IdentityRolesCollection.Select(i=>i.Id).FirstOrDefault(),

            };

            SelectedCreateTab = "person-create-tab";
            
            
            await NewPersonValidations.ClearAll();
            await CreatePersonModal.Show();
        }

        private async Task CloseCreatePersonModalAsync()
        {
            NewPerson = new PersonCreateDto{
                BirthDate = DateOnly.FromDateTime(DateTime.Now),
ClosedDate = DateOnly.FromDateTime(DateTime.Now),

                RegionId = RegionsCollection.Select(i=>i.Id).FirstOrDefault(),
IdentityUserId = IdentityUsersCollection.Select(i=>i.Id).FirstOrDefault(),
IdentityRoleId = IdentityRolesCollection.Select(i=>i.Id).FirstOrDefault(),

            };
            await CreatePersonModal.Hide();
        }

        private async Task OpenEditPersonModalAsync(PersonWithNavigationPropertiesDto input)
        {
            SelectedEditTab = "person-edit-tab";
            
            
            var person = await PeopleAppService.GetWithNavigationPropertiesAsync(input.Person.Id);
            
            EditingPersonId = person.Person.Id;
            EditingPerson = ObjectMapper.Map<PersonDto, PersonUpdateDto>(person.Person);
            
            await EditingPersonValidations.ClearAll();
            await EditPersonModal.Show();
        }

        private async Task DeletePersonAsync(PersonWithNavigationPropertiesDto input)
        {
            await PeopleAppService.DeleteAsync(input.Person.Id);
            await GetPeopleAsync();
        }

        private async Task CreatePersonAsync()
        {
            try
            {
                if (await NewPersonValidations.ValidateAll() == false)
                {
                    return;
                }

                await PeopleAppService.CreateAsync(NewPerson);
                await GetPeopleAsync();
                await CloseCreatePersonModalAsync();
            }
            catch (Exception ex)
            {
                await HandleErrorAsync(ex);
            }
        }

        private async Task CloseEditPersonModalAsync()
        {
            await EditPersonModal.Hide();
        }

        private async Task UpdatePersonAsync()
        {
            try
            {
                if (await EditingPersonValidations.ValidateAll() == false)
                {
                    return;
                }

                await PeopleAppService.UpdateAsync(EditingPersonId, EditingPerson);
                await GetPeopleAsync();
                await EditPersonModal.Hide();                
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









        protected virtual async Task OnUserNameChangedAsync(string? userName)
        {
            Filter.UserName = userName;
            await SearchAsync();
        }
        protected virtual async Task OnFirstNameChangedAsync(string? firstName)
        {
            Filter.FirstName = firstName;
            await SearchAsync();
        }
        protected virtual async Task OnLastNameChangedAsync(string? lastName)
        {
            Filter.LastName = lastName;
            await SearchAsync();
        }
        protected virtual async Task OnFullNameArabicChangedAsync(string? fullNameArabic)
        {
            Filter.FullNameArabic = fullNameArabic;
            await SearchAsync();
        }
        protected virtual async Task OnMobileChangedAsync(string? mobile)
        {
            Filter.Mobile = mobile;
            await SearchAsync();
        }
        protected virtual async Task OnPhoneChangedAsync(string? phone)
        {
            Filter.Phone = phone;
            await SearchAsync();
        }
        protected virtual async Task OnBirthDateMinChangedAsync(DateOnly? birthDateMin)
        {
            Filter.BirthDateMin = birthDateMin;
            await SearchAsync();
        }
        protected virtual async Task OnBirthDateMaxChangedAsync(DateOnly? birthDateMax)
        {
            Filter.BirthDateMax = birthDateMax;
            await SearchAsync();
        }
        protected virtual async Task OnMinBalanceMinChangedAsync(int? minBalanceMin)
        {
            Filter.MinBalanceMin = minBalanceMin;
            await SearchAsync();
        }
        protected virtual async Task OnMinBalanceMaxChangedAsync(int? minBalanceMax)
        {
            Filter.MinBalanceMax = minBalanceMax;
            await SearchAsync();
        }
        protected virtual async Task OnBalanceMinChangedAsync(int? balanceMin)
        {
            Filter.BalanceMin = balanceMin;
            await SearchAsync();
        }
        protected virtual async Task OnBalanceMaxChangedAsync(int? balanceMax)
        {
            Filter.BalanceMax = balanceMax;
            await SearchAsync();
        }
        protected virtual async Task OnAddressChangedAsync(string? address)
        {
            Filter.Address = address;
            await SearchAsync();
        }
        protected virtual async Task OnPosNameChangedAsync(string? posName)
        {
            Filter.PosName = posName;
            await SearchAsync();
        }
        protected virtual async Task OnIsClosedChangedAsync(bool? isClosed)
        {
            Filter.IsClosed = isClosed;
            await SearchAsync();
        }
        protected virtual async Task OnClosedDateMinChangedAsync(DateOnly? closedDateMin)
        {
            Filter.ClosedDateMin = closedDateMin;
            await SearchAsync();
        }
        protected virtual async Task OnClosedDateMaxChangedAsync(DateOnly? closedDateMax)
        {
            Filter.ClosedDateMax = closedDateMax;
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
        protected virtual async Task OnRegionIdChangedAsync(Guid? regionId)
        {
            Filter.RegionId = regionId;
            await SearchAsync();
        }
        protected virtual async Task OnIdentityUserIdChangedAsync(Guid? identityUserId)
        {
            Filter.IdentityUserId = identityUserId;
            await SearchAsync();
        }
        protected virtual async Task OnIdentityRoleIdChangedAsync(Guid? identityRoleId)
        {
            Filter.IdentityRoleId = identityRoleId;
            await SearchAsync();
        }
        

        private async Task GetRegionCollectionLookupAsync(string? newValue = null)
        {
            RegionsCollection = (await PeopleAppService.GetRegionLookupAsync(new LookupRequestDto { Filter = newValue })).Items;
        }

        private async Task GetIdentityUserCollectionLookupAsync(string? newValue = null)
        {
            IdentityUsersCollection = (await PeopleAppService.GetIdentityUserLookupAsync(new LookupRequestDto { Filter = newValue })).Items;
        }

        private async Task GetIdentityRoleCollectionLookupAsync(string? newValue = null)
        {
            IdentityRolesCollection = (await PeopleAppService.GetIdentityRoleLookupAsync(new LookupRequestDto { Filter = newValue })).Items;
        }





        private Task SelectAllItems()
        {
            AllPeopleSelected = true;
            
            return Task.CompletedTask;
        }

        private Task ClearSelection()
        {
            AllPeopleSelected = false;
            SelectedPeople.Clear();
            
            return Task.CompletedTask;
        }

        private Task SelectedPersonRowsChanged()
        {
            if (SelectedPeople.Count != PageSize)
            {
                AllPeopleSelected = false;
            }
            
            return Task.CompletedTask;
        }

        private async Task DeleteSelectedPeopleAsync()
        {
            var message = AllPeopleSelected ? L["DeleteAllRecords"].Value : L["DeleteSelectedRecords", SelectedPeople.Count].Value;
            
            if (!await UiMessageService.Confirm(message))
            {
                return;
            }

            if (AllPeopleSelected)
            {
                await PeopleAppService.DeleteAllAsync(Filter);
            }
            else
            {
                await PeopleAppService.DeleteByIdsAsync(SelectedPeople.Select(x => x.Person.Id).ToList());
            }

            SelectedPeople.Clear();
            AllPeopleSelected = false;

            await GetPeopleAsync();
        }


    }
}
