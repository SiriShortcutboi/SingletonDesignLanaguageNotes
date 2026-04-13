using System;
					
public class Program
{
	public static void Main()
	{
        //Design Patterns - Organize!!! 
        //Singleton - only one instance of the class
        //Manager, gamemanager, logger, email system, Main
        // 


	}
}

public class GameManager // SingletonClas
{
    private static GameManager _instance; 

    private GameManager() {}

    public static GameManager Instance
    {
        get
        {
            if(_instance == null);
            {
                Instance instance = new _instance; //slightly broken line
            }
            return _instance;
        }
    }
    

}