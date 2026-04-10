using UnityEngine;

public class MZGMovement : EnemyMovement
{
    [SerializeField] TriggerArea areFuga;
    [SerializeField] Transform fuga1;
    [SerializeField] Transform fuga2;
    private Transform player;

    private Vector3 posicaoFuga;
    private MZGrito zombie;

    private bool decidirFuga = false;

    void Start()
    {
        player = GameObject.Find("Player").transform;
        zombie = GetComponent<MZGrito>();
    }

    public void DefinirFuga()
    {

        if(!decidirFuga)
        {
            if(transform.position.x < player.position.x) posicaoFuga = transform.position - new Vector3(10f, 0, 0);
            else posicaoFuga = transform.position + new Vector3(10f, 0, 0);
            decidirFuga = true;

        }
        
        Fuga();
    }


    public void Fuga()
    {

        if(areFuga.naArea)
        {
            zombie.isAndando = true;

            base.Andar(transform.position, posicaoFuga, velocidade * Time.deltaTime, true);
            base.Virar(posicaoFuga.x);
        }


        if(transform.position == posicaoFuga)
        {
            zombie.isAndando = false;
            zombie.contadorAtaque = 0;
            zombie.isAtacando = false;
            decidirFuga = false;
            base.Virar(player.position.x);
        }
    }


}
