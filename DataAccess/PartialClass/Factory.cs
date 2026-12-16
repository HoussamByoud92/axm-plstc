using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    [Serializable]
    public partial class Factory
    {
        private string _compoundName;
        public string CompoundName
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_compoundName)) return _compoundName;
                return Name + " [ " + Region.Name + " | " + Province.Name + " | " + Commune.Name + " ]";
            }
            set => _compoundName = value;
        }
        public int Uiid { get; set; }

        public override bool Equals(object obj)
        {
            return obj is Factory factory &&
                   Name == factory.Name &&
                   Headquarters == factory.Headquarters &&
                   Latitude == factory.Latitude &&
                   Longitude == factory.Longitude &&
                   isPrincipal == factory.isPrincipal &&
                   CodeRegion == factory.CodeRegion &&
                   CodeProvince == factory.CodeProvince &&
                   CodeCommune == factory.CodeCommune &&
                   CodeLegalInformation == factory.CodeLegalInformation &&
                   ContactName == factory.ContactName &&
                   ContactPhone == factory.ContactPhone &&
                   DeclaredActivity == factory.DeclaredActivity &&
                   EqualityComparer<Commune>.Default.Equals(Commune, factory.Commune) &&
                   EqualityComparer<LegalInformation>.Default.Equals(LegalInformation, factory.LegalInformation) &&
                   EqualityComparer<Province>.Default.Equals(Province, factory.Province) &&
                   EqualityComparer<Region>.Default.Equals(Region, factory.Region) &&
                   EqualityComparer<ICollection<ManufacturedProduct>>.Default.Equals(ManufacturedProducts, factory.ManufacturedProducts) &&
                   EqualityComparer<ICollection<MechanismHangar>>.Default.Equals(MechanismHangars, factory.MechanismHangars);
        }

        public override int GetHashCode()
        {
            int hashCode = -2017240335;
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Headquarters);
            hashCode = hashCode * -1521134295 + Latitude.GetHashCode();
            hashCode = hashCode * -1521134295 + Longitude.GetHashCode();
            hashCode = hashCode * -1521134295 + isPrincipal.GetHashCode();
            hashCode = hashCode * -1521134295 + CodeRegion.GetHashCode();
            hashCode = hashCode * -1521134295 + CodeProvince.GetHashCode();
            hashCode = hashCode * -1521134295 + CodeCommune.GetHashCode();
            hashCode = hashCode * -1521134295 + CodeLegalInformation.GetHashCode();
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ContactName);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ContactPhone);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(DeclaredActivity);
            hashCode = hashCode * -1521134295 + EqualityComparer<Commune>.Default.GetHashCode(Commune);
            hashCode = hashCode * -1521134295 + EqualityComparer<LegalInformation>.Default.GetHashCode(LegalInformation);
            hashCode = hashCode * -1521134295 + EqualityComparer<Province>.Default.GetHashCode(Province);
            hashCode = hashCode * -1521134295 + EqualityComparer<Region>.Default.GetHashCode(Region);
            hashCode = hashCode * -1521134295 + EqualityComparer<ICollection<ManufacturedProduct>>.Default.GetHashCode(ManufacturedProducts);
            hashCode = hashCode * -1521134295 + EqualityComparer<ICollection<MechanismHangar>>.Default.GetHashCode(MechanismHangars);
            return hashCode;
        }
    }

    
}
