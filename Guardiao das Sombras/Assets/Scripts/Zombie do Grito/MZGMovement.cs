using UnityEngine;

public class MZGMovement : EnemyMovement
{
    [SerializeField] TriggerArea areFuga;
    [SerializeField] Transform fuga1;
    [SerializeField] Transform fuga2;
    private Transform player;

    private Vector3 posicaoFuga;
    private MZGrito zombie;

    void Start()
    {
        player = GameObject.Find("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        if(areFuga.naArea && !zombie.isAtacando)
        {
            if(transform.position.x < player.position.x)
            {
                posicaoFuga = fuga1.position;
            }
            else
            {
                posicaoFuga = fuga2.position;
            }

            zombie.isAndando = true;
            base.Andar(transform.position, posicaoFuga, velocidade * Time.deltaTime);
        }

        if(transform.position == posicaoFuga)
        {
            zombie.isAndando = false;
        }
    }
}
