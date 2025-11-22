using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour {

	public string menuSceneName = "MainMenu";

	public SceneFader sceneFader;

	public void Retry ()
	{
		Time.timeScale = 1f;                  // if you pause using timeScale = 0
		WaveSpawner.EnemiesAlive = 0;         // belt-and-suspenders reset
		sceneFader.FadeTo(SceneManager.GetActiveScene().name);
	}

	public void Menu ()
	{
		sceneFader.FadeTo(menuSceneName);
	}

}
