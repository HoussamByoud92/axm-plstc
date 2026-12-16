using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    [Serializable]
    public partial class Store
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

        public bool IsAdded { get; set; } = false;

        public override bool Equals(object obj)
        {
            return obj is Store store &&
                   Name == store.Name &&
                   Headquarters == store.Headquarters &&
                   Latitude == store.Latitude &&
                   Longitude == store.Longitude &&
                   isPrincipal == store.isPrincipal &&
                   CodeCommune == store.CodeCommune &&
                   CodeProvince == store.CodeProvince &&
                   CodeRegion == store.CodeRegion &&
                   CodeLegalInformation == store.CodeLegalInformation &&
                   EqualityComparer<Commune>.Default.Equals(Commune, store.Commune) &&
                   EqualityComparer<LegalInformation>.Default.Equals(LegalInformation, store.LegalInformation) &&
                   EqualityComparer<ICollection<PlasticBagExportersActivity>>.Default.Equals(PlasticBagExportersActivities, store.PlasticBagExportersActivities) &&
                   EqualityComparer<ICollection<PlasticBagImportersActivity>>.Default.Equals(PlasticBagImportersActivities, store.PlasticBagImportersActivities) &&
                   EqualityComparer<Province>.Default.Equals(Province, store.Province) &&
                   EqualityComparer<Region>.Default.Equals(Region, store.Region);
        }

        public override int GetHashCode()
        {
            int hashCode = -1549561753;
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Headquarters);
            hashCode = hashCode * -1521134295 + Latitude.GetHashCode();
            hashCode = hashCode * -1521134295 + Longitude.GetHashCode();
            hashCode = hashCode * -1521134295 + isPrincipal.GetHashCode();
            hashCode = hashCode * -1521134295 + CodeCommune.GetHashCode();
            hashCode = hashCode * -1521134295 + CodeProvince.GetHashCode();
            hashCode = hashCode * -1521134295 + CodeRegion.GetHashCode();
            hashCode = hashCode * -1521134295 + CodeLegalInformation.GetHashCode();
            hashCode = hashCode * -1521134295 + EqualityComparer<Commune>.Default.GetHashCode(Commune);
            hashCode = hashCode * -1521134295 + EqualityComparer<LegalInformation>.Default.GetHashCode(LegalInformation);
            hashCode = hashCode * -1521134295 + EqualityComparer<ICollection<PlasticBagExportersActivity>>.Default.GetHashCode(PlasticBagExportersActivities);
            hashCode = hashCode * -1521134295 + EqualityComparer<ICollection<PlasticBagImportersActivity>>.Default.GetHashCode(PlasticBagImportersActivities);
            hashCode = hashCode * -1521134295 + EqualityComparer<Province>.Default.GetHashCode(Province);
            hashCode = hashCode * -1521134295 + EqualityComparer<Region>.Default.GetHashCode(Region);
            return hashCode;
        }
    }
}
