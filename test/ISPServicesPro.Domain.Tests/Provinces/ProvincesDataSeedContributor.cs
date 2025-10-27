using System;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Uow;
using ISPServicesPro.Provinces;

namespace ISPServicesPro.Provinces
{
    public class ProvincesDataSeedContributor : IDataSeedContributor, ISingletonDependency
    {
        private bool IsSeeded = false;
        private readonly IProvinceRepository _provinceRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;

        public ProvincesDataSeedContributor(IProvinceRepository provinceRepository, IUnitOfWorkManager unitOfWorkManager)
        {
            _provinceRepository = provinceRepository;
            _unitOfWorkManager = unitOfWorkManager;

        }

        public async Task SeedAsync(DataSeedContext context)
        {
            if (IsSeeded)
            {
                return;
            }

            await _provinceRepository.InsertAsync(new Province
            (
                id: Guid.Parse("f6f12338-fe31-43d3-b999-962c348606fc"),
                name: "34e9f87d55c94e13ad6777b33d37b2a41d4df3af28db40e9b52e63d4aa40f1",
                order: 1486073873,
                isActive: true
            ));

            await _provinceRepository.InsertAsync(new Province
            (
                id: Guid.Parse("4cf3469e-9b91-4da9-9014-c575c8d232bd"),
                name: "73c245f7490244c",
                order: 1209634092,
                isActive: true
            ));

            await _unitOfWorkManager!.Current!.SaveChangesAsync();

            IsSeeded = true;
        }
    }
}