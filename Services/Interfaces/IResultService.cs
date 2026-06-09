namespace backend.Services.Interfaces;

using backend.DTOs;

public interface IResultService
{
    Task<ApiResponseDto> RevealResultsAsync();
    Task<ApiResponseDto> HideResultsAsync();
    Task<ApiResponseDto<IEnumerable<ResultResponseDto>>> GetResultsAsync();
}
