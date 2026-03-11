using MongoDB.Bson.Serialization.Attributes;

namespace CatalogService.Entities
{
    public class ProductBrand:BaseEntity
    {
        [BsonElement("Name")]
        public string Name { get; set; }
    }
}
