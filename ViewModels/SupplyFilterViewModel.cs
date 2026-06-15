using MedicalSupplies.Mvc.ViewModels;

namespace MedicalSupplies.Mvc.ViewModels;

public class SupplyFilterViewModel
{
    public int? CategoryId { get; set; }

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }

    public List<SupplyListItemViewModel>
        Supplies { get; set; }
            = new();
}