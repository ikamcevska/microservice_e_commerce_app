using MongoDB.Bson.Serialization.Attributes;

namespace CatalogService.Entities
{
    public class ProductType : BaseEntity
    {
        [BsonElement("Name")]
        public string Name { get; set; }
    }
}
