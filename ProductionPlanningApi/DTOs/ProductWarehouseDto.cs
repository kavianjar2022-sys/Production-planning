namespace ProductionPlanningApi.DTOs
{
    /// <summary>
    /// DTO برای محصول از Product Warehouse API
    /// </summary>
    public class ProductWarehouseDto
    {
        public int Id { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Market { get; set; } = string.Empty;
        public string Customer { get; set; } = string.Empty;
        
        // مشخصات فنی
        public decimal BrimfulCapacity { get; set; }
        public decimal Weight { get; set; }
        public decimal Diameter { get; set; }
        public decimal Height { get; set; }
        public string Color { get; set; } = string.Empty;
        public string Finish { get; set; } = string.Empty;
        
        // اطلاعات پالت
        public int NumberOfBottlesInPallet { get; set; }
        public int NumberOfLayers { get; set; }
        public int BottlesPerLayer { get; set; }
        public decimal PalletTotalWeight { get; set; }
        
        // موجودی
        public int CurrentInventory { get; set; }
    }

    /// <summary>
    /// لیست محصولات با پشتیبانی از Pagination
    /// </summary>
    public class ProductWarehouseListDto
    {
        public List<ProductWarehouseDto> Products { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
