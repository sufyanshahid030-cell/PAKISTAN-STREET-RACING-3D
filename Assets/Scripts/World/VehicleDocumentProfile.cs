using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Player road documents. Values persist locally and are checked by traffic police.</summary>
    public sealed class VehicleDocumentProfile : MonoBehaviour
    {
        private const string LicenceKey = "PSR_Doc_Licence";
        private const string RegistrationKey = "PSR_Doc_Registration";
        private const string InsuranceKey = "PSR_Doc_Insurance";
        private const string FitnessKey = "PSR_Doc_Fitness";

        public bool HasDrivingLicence { get; private set; }
        public bool HasRegistration { get; private set; }
        public bool HasInsurance { get; private set; }
        public bool HasVehicleFitness { get; private set; }
        public bool AllClear => HasDrivingLicence && HasRegistration && HasInsurance && HasVehicleFitness;

        private void Awake()
        {
            HasDrivingLicence = PlayerPrefs.GetInt(LicenceKey, 1) == 1;
            HasRegistration = PlayerPrefs.GetInt(RegistrationKey, 1) == 1;
            HasInsurance = PlayerPrefs.GetInt(InsuranceKey, 1) == 1;
            HasVehicleFitness = PlayerPrefs.GetInt(FitnessKey, 1) == 1;
        }

        public void SetDocuments(bool licence, bool registration, bool insurance, bool fitness)
        {
            HasDrivingLicence = licence;
            HasRegistration = registration;
            HasInsurance = insurance;
            HasVehicleFitness = fitness;
            PlayerPrefs.SetInt(LicenceKey, licence ? 1 : 0);
            PlayerPrefs.SetInt(RegistrationKey, registration ? 1 : 0);
            PlayerPrefs.SetInt(InsuranceKey, insurance ? 1 : 0);
            PlayerPrefs.SetInt(FitnessKey, fitness ? 1 : 0);
            PlayerPrefs.Save();
        }

        public bool TryPurchaseMissingDocuments(PlayerProgression wallet)
        {
            if (AllClear || wallet == null) return false;
            int total = (!HasDrivingLicence ? 1500 : 0) +
                (!HasRegistration ? 2500 : 0) +
                (!HasInsurance ? 2000 : 0) +
                (!HasVehicleFitness ? 1200 : 0);
            if (total <= 0 || !wallet.TrySpendCash(total)) return false;
            SetDocuments(true, true, true, true);
            return true;
        }

        public string MissingDocuments()
        {
            if (AllClear) return "Documents clear";
            string result = "";
            if (!HasDrivingLicence) result += "Driving licence, ";
            if (!HasRegistration) result += "Vehicle registration, ";
            if (!HasInsurance) result += "Insurance, ";
            if (!HasVehicleFitness) result += "Vehicle fitness, ";
            return result.TrimEnd(' ', ',');
        }
    }
}
