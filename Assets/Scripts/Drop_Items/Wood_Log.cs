using UnityEngine;

public class Wood_Log : MonoBehaviour
{
    [Header("Configurações da Animação")]
    [Tooltip("A distância de queda abaixo da posição inicial (offset para baixo).")]
    [SerializeField]
    private float distanciaQueda = 2f;

    [Tooltip("A 'gravidade' simulada. Valores maiores aceleram a queda.")]
    [SerializeField]
    private float gravidadeSimulada = 9.8f;

    [Tooltip("A força inicial para cima aplicada após cada 'quique'.")]
    [SerializeField]
    private float forcaQuiqueInicial = 8f;

    [Tooltip("A redução da força do 'quique' a cada colisão. 0 = não perde força, 1 = para imediatamente.")]
    [Range(0f, 1f)]
    [SerializeField]
    private float amortecimentoQuique = 0.5f;

    [Tooltip("A quantidade de 'quiques' que o objeto fará antes de parar.")]
    [SerializeField]
    private int numeroMaximoQuiques = 2;

    //[Tooltip("A velocidade horizontal do objeto. Positivo para direita, negativo para esquerda.")]
    //[SerializeField]
    private float velocidadeHorizontal;

    // Variáveis de controle internas
    private Vector3 posicaoInicial;
    private float alturaInicial; // Calculada dinamicamente baseada na posição de instanciação
    private float alturaDoChao; // Calculada dinamicamente baseada na posição de instanciação
    private float velocidadeVerticalAtual;
    private int quiquesRestantes;
    private bool animando = false;
    private float forcaAtualDoQuique;

    void Start()
    {
        // Salva a posição inicial do objeto
        posicaoInicial = transform.position;
        // Define a altura inicial baseada na posição Y de instanciação
        alturaInicial = posicaoInicial.y;
        // Calcula a altura do chão baseada na posição inicial menos a distância de queda
        alturaDoChao = posicaoInicial.y - distanciaQueda;
        velocidadeHorizontal = Random.Range(-1f, 1f);
        // Inicia a animação ao começar o jogo
        IniciarAnimacao();
    }

    void Update()
    {
        if (!animando) return; // Se não estiver animando, não faz nada

        // Aplica a 'gravidade' à velocidade vertical
        velocidadeVerticalAtual -= gravidadeSimulada * Time.deltaTime;

        // Atualiza a posição Y com a velocidade vertical
        transform.position += new Vector3(0, velocidadeVerticalAtual * Time.deltaTime, 0);

        // Atualiza a posição X com a velocidade horizontal
        transform.position += new Vector3(velocidadeHorizontal * Time.deltaTime, 0, 0);

        // Verifica se o objeto "atingiu" o chão
        if (transform.position.y <= alturaDoChao)
        {
            // Garante que a posição Y não passe do chão
            transform.position = new Vector3(transform.position.x, alturaDoChao, transform.position.z);

            if (quiquesRestantes > 0)
            {
                // Reduz a força do quique a cada vez
                forcaAtualDoQuique *= (1f - amortecimentoQuique);

                // Aplica a força do quique para cima
                velocidadeVerticalAtual = forcaAtualDoQuique;

                quiquesRestantes--;
            }
            else
            {
                // Parar a animação quando os quiques acabarem
                animando = false;
                velocidadeVerticalAtual = 0; // Zera a velocidade vertical
                velocidadeHorizontal = 0; // Zera a velocidade horizontal para parar o movimento
            }
        }
    }

    /// <summary>
    /// Inicia a animação do zero.
    /// </summary>
    [ContextMenu("Iniciar Animação")]
    public void IniciarAnimacao()
    {
        // Posiciona o objeto na altura inicial
        transform.position = new Vector3(posicaoInicial.x, alturaInicial, posicaoInicial.z);

        velocidadeVerticalAtual = 0; // Começa sem velocidade vertical
        quiquesRestantes = numeroMaximoQuiques;
        forcaAtualDoQuique = forcaQuiqueInicial; // Reseta a força do quique
        animando = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerInventory>().totalWood++;
            Destroy(gameObject);
        }
    }
}