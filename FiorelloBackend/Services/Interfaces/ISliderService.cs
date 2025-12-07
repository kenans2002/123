using FiorelloBackend.Views.Sliders;

namespace FiorelloBackend.Services.Interfaces
{
    public interface ISliderService
    {
        Task<IEnumerable<SliderUIVM>> GetAllAsync();
        Task<SliderInfoUIVM> GetInfoAsync();
    }
}
