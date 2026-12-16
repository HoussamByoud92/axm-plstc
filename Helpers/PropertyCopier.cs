using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helpers
{
    public class PropertyCopier<TParent, TChild> where TParent : class
                                             where TChild : class
    {
        public static void Copy(TParent parent, TChild child)
        {
            var parentProperties = parent.GetType().GetProperties();
            var childProperties = child.GetType().GetProperties();

            foreach (var parentProperty in parentProperties)
            {
                foreach (var childProperty in childProperties)
                {
                    if (parentProperty.Name == childProperty.Name && parentProperty.PropertyType == childProperty.PropertyType 
                        && parentProperty.Name != "Id" && parentProperty.Name != "CodeFactory" && parentProperty.Name != "CodeStore"
                        && parentProperty.Name != "CodeSourceSupplyOfRawMaterial" && parentProperty.Name != "Factory"
                        && parentProperty.Name != "SourceSupplyOfRawMaterial" && parentProperty.Name != "Store"
                        && parentProperty.PropertyType.Name != "ICollection`1" && parentProperty.Name != "CreatedDate")
                    {
                        childProperty.SetValue(child, parentProperty.GetValue(parent));
                        break;
                    }
                }
            }
        }
    }
}
