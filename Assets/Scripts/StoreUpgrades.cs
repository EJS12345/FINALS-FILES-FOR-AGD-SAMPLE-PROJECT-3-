using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace BusinessTycoonSim
{
    // This class defines our storeupgrade class that is instanced for each store upgrade in the game
    public class storeupgrade : MonoBehaviour
    {
        const string PurchaseText = "PURCHASED";

        // Store upgrades increase the multiplier for the store
        private float upgradeMultiplier;

        // Cost to unlock the upgrade
        private float upgradeCost;

        // The name of the upgrade
        private string upgradeName;

        // This stores if the upgrade is unlocked or not
        private bool upgradeUnlocked;

        // Reference to the store this upgrade is associated with
        private Store store;

        // UI References
        public TextMeshProUGUI ButtonText;
        public Button UpgradeButton;

        public GameObject UpgradePrefab;

        public float UpgradeMultiplier
        {
            get { return upgradeMultiplier; }
            set { upgradeMultiplier = value; }
        }

        public float UpgradeCost
        {
            get { return upgradeCost; }
            set { upgradeCost = value; }
        }

        public string UpgradeName
        {
            get { return upgradeName; }
            set { upgradeName = value; }
        }

        public bool UpgradeUnlocked
        {
            get { return upgradeUnlocked; }
            set { upgradeUnlocked = value; }
        }

        public Store Store
        {
            get { return store; }
            set { store = value; }
        }

        public static void CreateStoreUpgrade(float UpgradeCost, float UpgradeMultiplier, Store Storeobj, string UpgradeName)
        {
            GameObject NewUpgrade = (GameObject)Instantiate(Resources.Load("Prefabs/UpgradePrefab"));

            storeupgrade StoreUpgrade = NewUpgrade.GetComponent<storeupgrade>();

            StoreUpgrade.UpgradeCost = UpgradeCost;
            StoreUpgrade.UpgradeMultiplier = UpgradeMultiplier;
            StoreUpgrade.Store = Storeobj;
            StoreUpgrade.UpgradeName = UpgradeName;
            StoreUpgrade.UpgradePrefab = NewUpgrade;

            // Add upgrade to upgrade list in GameManager
            GameManager.StoreUpgrades.Add(StoreUpgrade);
        }

        void OnEnable()
        {
            GameManager.OnUpdateBalance += StoreUpgradeAvailable;
            LoadGameData.OnLoadDataComplete += StoreUpgradeAvailable;
        }

        void OnDisable()
        {
            GameManager.OnUpdateBalance -= StoreUpgradeAvailable;
            LoadGameData.OnLoadDataComplete -= StoreUpgradeAvailable;
        }

        // Unlock the upgrade
        public void UnlockUpgrade()
        {
            if (UpgradeUnlocked)
                return;

            if (GameManager.CanBuy(UpgradeCost))
            {
                GameManager.AddToBalance(-UpgradeCost);

                UpgradeUnlocked = true;

                Store.CurrentMultiplier = Store.CurrentMultiplier + UpgradeMultiplier;

                StoreUpgradeAvailable();
            }
        }

        // Observer update
        public void StoreUpgradeAvailable()
        {
            if (UpgradeUnlocked)
                ButtonText.text = PurchaseText;

            if (!UpgradeUnlocked && GameManager.CanBuy(UpgradeCost))
                UpgradeButton.interactable = true;
            else
                UpgradeButton.interactable = false;
        }
    }
}