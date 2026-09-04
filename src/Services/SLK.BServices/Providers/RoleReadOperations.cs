using Core.Data.Models;
using Core.Hosting.Interfaces;
using Microsoft.Extensions.Logging;
using SLK.DataAccess.Repositories.Contracts;
using SLK.Dto.Interfaces;
using SLK.Models;
using SLK.Services.Operations.Contracts;
using System.Threading;
using System.Threading.Tasks;

namespace SLK.Services.Operations.Providers
{
    public class RoleReadOperations : IRoleReadOperations
    {
        private readonly IRoleQueryRepository _roleQueryRepository;
        private readonly IDtoMappers _dtoMappers;
        private readonly ICommonMapper _commonMapper;

        public RoleReadOperations(IRoleQueryRepository roleQueryRepository, IDtoMappers dtoMappers, ICommonMapper commonMapper)
        {
            _roleQueryRepository = roleQueryRepository;
            _dtoMappers = dtoMappers;
            _commonMapper = commonMapper;
        }

        public async Task<RoleModel?> GetRoleByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var roleDto = await _roleQueryRepository.GetRoleByIdAsync(id, cancellationToken);
            if (roleDto == null) return null;
            return _dtoMappers.ToModel(roleDto);
        }

        public async Task<PaginatedResultModel<SearchRoleResultModel>> SearchRolesAsync(FilterRequestModel filterRequest, CancellationToken cancellationToken = default)
        {
            if (filterRequest.Pagination == null) filterRequest.Pagination = PaginationModel.Default;

            var filterDto = _commonMapper.ToDto(filterRequest);

            var paginatedResult = await _roleQueryRepository.SearchRolesAsync(filterDto, cancellationToken);

            return _commonMapper.ToPaginatedResultModel(
                paginatedResult,
                dto => _dtoMappers.ToModel(dto)
            );
        }

        public async Task<System.Collections.Generic.IList<RoleModel>> GetAllRolesAsync(CancellationToken cancellationToken = default)
        {
            var dtos = await _roleQueryRepository.GetAllRolesAsync(cancellationToken);
            return System.Linq.Enumerable.ToList(System.Linq.Enumerable.Select(dtos, d => _dtoMappers.ToModel(d)));
        }
    }
}

