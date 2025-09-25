using System.Xml.Serialization;
using System.IO;
using System.Text;
using Xunit;
using Feeds;

namespace Feeds.Tests
{
    public class ItemTests
    {
        [Fact]
        public void Item_DefaultPropertiesAreNull()
        {
            var item = new Item();

            Assert.Null(item.Title);
            Assert.Null(item.Description);
            Assert.Null(item.Category);
        }

        [Fact]
        public void Item_CanSetTitle()
        {
            var item = new Item();

            item.Title = "Test Title";

            Assert.Equal("Test Title", item.Title);
        }

        [Fact]
        public void Item_CanSetDescription()
        {
            var item = new Item();

            item.Description = "Test Description";

            Assert.Equal("Test Description", item.Description);
        }

        [Fact]
        public void Item_CanSetCategory()
        {
            var item = new Item();

            item.Category = "Test Category";

            Assert.Equal("Test Category", item.Category);
        }

        [Fact]
        public void Item_CanSetAllProperties()
        {
            var item = new Item
            {
                Title = "News Title",
                Description = "News Description",
                Category = "Technology"
            };

            Assert.Equal("News Title", item.Title);
            Assert.Equal("News Description", item.Description);
            Assert.Equal("Technology", item.Category);
        }

        [Fact]
        public void Item_XmlSerialization_SerializesCorrectly()
        {
            var item = new Item
            {
                Title = "Test Title",
                Description = "Test Description",
                Category = "Test Category"
            };

            var serializer = new XmlSerializer(typeof(Item));
            var sb = new StringBuilder();
            using (var writer = new StringWriter(sb))
            {
                serializer.Serialize(writer, item);
            }

            var xml = sb.ToString();
            Assert.Contains("<title>Test Title</title>", xml);
            Assert.Contains("<description>Test Description</description>", xml);
            Assert.Contains("<category>Test Category</category>", xml);
        }

        [Fact]
        public void Item_XmlSerialization_DeserializesCorrectly()
        {
            var xml = @"<?xml version=""1.0""?>
<item>
    <title>Deserialized Title</title>
    <description>Deserialized Description</description>
    <category>Deserialized Category</category>
</item>";

            var serializer = new XmlSerializer(typeof(Item));
            Item item;
            using (var reader = new StringReader(xml))
            {
                item = (Item)serializer.Deserialize(reader);
            }

            Assert.NotNull(item);
            Assert.Equal("Deserialized Title", item.Title);
            Assert.Equal("Deserialized Description", item.Description);
            Assert.Equal("Deserialized Category", item.Category);
        }

        [Fact]
        public void Item_EmptyStringProperties()
        {
            var item = new Item
            {
                Title = "",
                Description = "",
                Category = ""
            };

            Assert.Equal("", item.Title);
            Assert.Equal("", item.Description);
            Assert.Equal("", item.Category);
        }

        [Theory]
        [InlineData("Short")]
        [InlineData("This is a very long title that contains many words and should still work correctly")]
        [InlineData("Title with special characters: @#$%^&*()")]
        [InlineData("Title\nwith\nnewlines")]
        public void Item_VariousTitleFormats(string title)
        {
            var item = new Item { Title = title };

            Assert.Equal(title, item.Title);
        }

        [Fact]
        public void Item_HasCorrectXmlRootAttribute()
        {
            var type = typeof(Item);
            var xmlRootAttribute = type.GetCustomAttributes(typeof(XmlRootAttribute), false)
                                       .FirstOrDefault() as XmlRootAttribute;

            Assert.NotNull(xmlRootAttribute);
            Assert.Equal("item", xmlRootAttribute.ElementName);
        }

        [Fact]
        public void Item_PropertiesHaveCorrectXmlElementAttributes()
        {
            var type = typeof(Item);

            var titleProperty = type.GetProperty("Title");
            var titleAttribute = titleProperty.GetCustomAttributes(typeof(XmlElementAttribute), false)
                                              .FirstOrDefault() as XmlElementAttribute;
            Assert.NotNull(titleAttribute);
            Assert.Equal("title", titleAttribute.ElementName);

            var descProperty = type.GetProperty("Description");
            var descAttribute = descProperty.GetCustomAttributes(typeof(XmlElementAttribute), false)
                                           .FirstOrDefault() as XmlElementAttribute;
            Assert.NotNull(descAttribute);
            Assert.Equal("description", descAttribute.ElementName);

            var catProperty = type.GetProperty("Category");
            var catAttribute = catProperty.GetCustomAttributes(typeof(XmlElementAttribute), false)
                                          .FirstOrDefault() as XmlElementAttribute;
            Assert.NotNull(catAttribute);
            Assert.Equal("category", catAttribute.ElementName);
        }
    }
}