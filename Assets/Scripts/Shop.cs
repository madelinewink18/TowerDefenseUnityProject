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

	public void SelectStandardTurret()
	{
		Debug.Log("Damage Turret Selected");
		buildManager.SelectTurretToBuild(damageTurret);
	}

	public void SelectMissileLauncher()
	{
		Debug.Log("Money Tower Selected");
		buildManager.SelectTurretToBuild(moneyTurret);
	}

	public void SelectLaserBeamer()
	{
		Debug.Log("Supply Tower Selected");
		buildManager.SelectTurretToBuild(supplyTurret);
	}
	
	public void SelectStandardTurret1()
	{
    	Debug.Log("Medical Tower Selected");
    	buildManager.SelectTurretToBuild(medicalTurret);
	}
}
