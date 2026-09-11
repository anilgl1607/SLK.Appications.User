using Core.Data.Models;
using Core.Hosting.Interfaces;
using SLK.DataAccess.Repositories.Contracts;
using SLK.Dto;
using SLK.Dto.Interfaces;
using SLK.Models;
using SLK.Services.Operations.Contracts;

namespace SLK.Services.Operations.Providers
{
    public class UserReadOperations : IUserReadOperations
    {
        private readonly IUserQueryRepository _userQueryRepository;
        private readonly IDtoMappers _dtoMappers;
        private readonly ICommonMapper _commonMapper;

        public UserReadOperations(IUserQueryRepository userQueryRepository, IDtoMappers dtoMappers,
            ICommonMapper commonMapper)
        {
            _userQueryRepository = userQueryRepository;
            _dtoMappers = dtoMappers;
            _commonMapper = commonMapper;
        }

        public async Task<UserModel?> GetUserByIdAsync(long id, CancellationToken cancellationToken)
        {
            var userDto = await _userQueryRepository.GetUserByIdAsync(id, cancellationToken);
            if (userDto == null)
            {
                return null;
            }
            return _dtoMappers.ToModel(userDto);
        }
        public async Task<PaginatedResultModel<SearchUserResultModel>> SearchUsers(FilterRequestModel filterRequest, CancellationToken cancellationToken)
        {
            if (filterRequest.Pagination == null) filterRequest.Pagination = PaginationModel.Default;

            var filterdto = _commonMapper.ToDto(filterRequest);

            var paginatedResult = await _userQueryRepository.SearchUsers(filterdto, cancellationToken);

            return _commonMapper.ToPaginatedResultModel(
                paginatedResult,
                dto => _dtoMappers.ToModel(dto)
            );
        }

        public async Task<System.Collections.Generic.IList<UserModel>> GetAllUsersAsync(CancellationToken cancellationToken)
        {
            var dtos = await _userQueryRepository.GetAllUsersAsync(cancellationToken);
            return System.Linq.Enumerable.ToList(System.Linq.Enumerable.Select(dtos, d => _dtoMappers.ToModel(d)));
        }

        public async Task<PaginatedResultModel<SearchBranchUserResultModel>> SearchBranchUsersAsync(FilterRequestModel filterRequest, CancellationToken cancellationToken = default)
        {
            if (filterRequest.Pagination == null) filterRequest.Pagination = PaginationModel.Default;

            var filterdto = _commonMapper.ToDto(filterRequest);

            var paginatedResult = await _userQueryRepository.SearchBranchUsersAsync(filterdto, cancellationToken);

            return _commonMapper.ToPaginatedResultModel(
                paginatedResult,
                dto => _dtoMappers.ToModel(dto)
            );
        }
    }
}
