using System;

namespace Carelike.Models.AdminModel
{
    public class CustomerStateMappingModel
    {
        public int CustomerStateMapId { get; set; }
        public int CuatomerId { get; set; }
        public int CategoryId { get; set; }
        public int RegionDefinitionId { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}