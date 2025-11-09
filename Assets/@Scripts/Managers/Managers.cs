using System.Resources;
using UnityEngine;

public class Managers : MonoBehaviour
{
    

    static Managers s_instance;
    static Managers Instance { get { Init(); return s_instance; } }
    //Contents
    QueueManager _queue = new QueueManager();
    BreadManager _bread = new BreadManager();
    CustomerManager _customer = new CustomerManager();
    PurchaseManager _purchase = new PurchaseManager();
    MoneyManager _money = new MoneyManager();
    PaymentManager _payment = new PaymentManager();



    public static QueueManager Queue { get { return Instance._queue; } }
    public static BreadManager Bread { get { return Instance._bread; } }
    public static CustomerManager Customer { get { return Instance._customer; } }
    public static PurchaseManager Purchase { get { return Instance._purchase; } }
    public static MoneyManager Money { get { return Instance._money; } }
    public static PaymentManager Payment { get { return Instance._payment; } }


    //Core
    GameManager _game = new GameManager();
    DataManager _data = new DataManager();
    ResourceManager _resource = new ResourceManager();
    UIManager _ui = new UIManager();
    PoolManager _pool = new PoolManager();

    public static GameManager Game { get { return Instance._game; } }
    public static ResourceManager Resource { get { return Instance._resource; } }
    public static DataManager Data { get { return Instance._data; } }
    public static UIManager UI { get { return Instance._ui; } }
    public static PoolManager Pool { get { return Instance._pool; } }

    public static void Init()
    {
        if (s_instance == null)
        {
            GameObject go = GameObject.Find("@Managers");
            if (go == null)
            {
                go = new GameObject { name = "@Managers" };
                go.AddComponent<Managers>();
            }
            DontDestroyOnLoad(go);
            s_instance = go.GetComponent<Managers>();

            s_instance._data.Init();
            s_instance._game.Init();
        }
    }

    void Update()
    {
        s_instance._game.Update();
    }

    public static void Clear()
    {

    }


}
