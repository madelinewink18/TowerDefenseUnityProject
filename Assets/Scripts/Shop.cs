using UnityEngine;

public class Shop : MonoBehaviour 
{
    public TurretBlueprint damageTurret;
    public TurretBlueprint moneyTurret;
    public TurretBlueprint supplyTurret;
    public TurretBlueprint medicalTurret;

    BuildManager buildManager;

    void Start ()
    {
        buildManager = BuildManager.instance;
    }

    public void SelectDamageTurret()
    {
        Debug.Log("Damage Turret Selected");
        buildManager.SelectTurretToBuild(damageTurret);
    }

    public void SelectMoneyTurret()
    {
        Debug.Log("Money Tower Selected");
        buildManager.SelectTurretToBuild(moneyTurret);
    }

    public void SelectSupplyTurret()
    {
        Debug.Log("Supply Tower Selected");
        buildManager.SelectTurretToBuild(supplyTurret);
    }
    
    public void SelectMedicalTurret()
    {
        Debug.Log("Medical Tower Selected");
        buildManager.SelectTurretToBuild(medicalTurret);
    }
}

/*public class Shop : MonoBehaviour 
{
    public TurretBlueprint damageTurret;
    public TurretBlueprint moneyTurret;
    public TurretBlueprint supplyTurret;
    public TurretBlueprint medicalTurret;

    BuildManager buildManager;

    void Start ()
    {
        buildManager = BuildManager.instance;
    }

    public void SelectDamageTurret()
    {
        Debug.Log("Damage Turret Selected");
        buildManager.SelectTurretToBuild(damageTurret);
    }

    public void SelectMoneyTurret()
    {
        Debug.Log("Money Tower Selected");
        buildManager.SelectTurretToBuild(moneyTurret);
    }

    public void SelectSupplyTurret()
    {
        Debug.Log("Supply Tower Selected");
        buildManager.SelectTurretToBuild(supplyTurret);
    }
    
    public void SelectMedicalTurret()
    {
        Debug.Log("Medical Tower Selected");
        buildManager.SelectTurretToBuild(medicalTurret);
    }
}*/
