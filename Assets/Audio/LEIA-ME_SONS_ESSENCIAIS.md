# Sons essenciais do jogo: guia para a Unity

Este guia substitui o `LEIA-ME_SONS.md`. São 27 arquivos: 24 efeitos (mono) e 3 músicas (estéreo).
Os quadros contam a 24 por segundo, a partir do começo da animação. Use **Animation Events**: quando a fase 2 acelera, o som acompanha.

## Regras gerais
- Volumes de partida: música 1,0, efeitos 0,5, lança 0,35.
- Todos os efeitos tocam com `PlayOneShot()`. Nenhum é loop.
- Nos sons que se repetem, **sorteie o pitch entre 0,94 e 1,06** a cada vez. É isso que evita a sensação de som repetido com um arquivo só. O pitch é do AudioSource, então use um AudioSource para a lança, um para os passos e um para o boss. Nos rugidos, no uivo, no amuleto e na derrota, deixe o pitch em 1.
- Spatial Blend = 0 (2D), sem Reverb Zone.
- Importação dos efeitos: *Force To Mono* ligado, *Vorbis*, qualidade 50, *Compressed In Memory* (os curtos, como passo, pulo e lança, em *Decompress On Load*).
- Importação das músicas: *Vorbis*, qualidade 50, *Streaming*, *Force To Mono* desligado.

## Boss
| Arquivo | Quando tocar |
|---|---|
| Boss_rugido_apresentacao | apresentação, quadro 60; transição 1 para 2, quadro 58; transição 2 para 3, quadro 63 |
| Boss_corte_1 | corte triplo, quadros 8, 23 e 37 |
| Boss_rasteira_corte | espada rasteira, quadro 20 |
| Boss_cuspe_1 | chuva de gosma, quadros 22, 29, 36, 43 e 50 |
| Boss_gosma_impacto_1 | cada gota, ao tocar o chão |
| Boss_enfincar_impacto | enfincar espada, quadro 20 |
| Boss_espadas_saem | enfincar espada, quadro 42 |
| Boss_mergulho_desce | mergulho 1, quadro 0 |
| Boss_mergulho_sobe | mergulho 3, quadro 0 |
| Boss_dano_1 | em 1 de cada 3 lanças que acertam, e no quadro 0 das duas transições |
| Boss_derrota | derrota, quadro 0 |

## Lobo e escudo
| Arquivo | Quando tocar |
|---|---|
| Lobo_invocacao | lobo 1, quadro 0, e quando ele se desfaz em fumaça (lobo 5, quadro 2) |
| Lobo_rugido_empurra | lobo 2, quadro 17 |
| Lobo_pata_impacto | pata, quadro 0 |
| Lobo_uivo | lobo 4, quadro 23 |
| Escudo_tiro_1 | primeiro e segundo tiro no escudo |
| Escudo_quebra | terceiro tiro |

## Jogador e lança
| Arquivo | Quando tocar |
|---|---|
| Jogador_amuleto | quando a flor começa a brilhar |
| Jogador_passo_1 | cada pé no chão, e ao aterrissar do pulo |
| Jogador_pulo | ao sair do chão |
| Jogador_dano_1 | ao perder uma vida |
| Jogador_morte | ao perder a última vida |
| Lanca_arremesso_1 | quando a lança sai da mão. É um "zap" elétrico curto (0,3 s): começa logo no início do arquivo, então toque no quadro exato |
| Lanca_acerto_1 | acertou o boss; em parede ou chão, com metade do volume |

## Música (versão nova)
| Arquivo | Quando tocar |
|---|---|
| musica_fase1 | fases 1 e 2, em loop (2 min). Começa no quadro 67 da apresentação, para o primeiro golpe da orquestra cair junto com a boca abrindo |
| musica_fase3 | fase 3, em loop (2 min). Começa **do início do arquivo** no quadro 70 da transição 2 para 3: ela já entra no clímax |
| vitoria | quando o elmo cai, depois da derrota (15 s, sem loop). Se quiser mais discreta, volume 0,7 |

Mudou em relação ao guia anterior: as duas músicas **não** precisam mais começar juntas. O rugido cobre a troca. Coloque os arquivos novos por cima dos antigos e troque o script por este:

```csharp
using System.Collections;
using UnityEngine;

public class MusicaDoBoss : MonoBehaviour
{
    public AudioSource fase1; // musica_fase1, Loop ligado
    public AudioSource fase3; // musica_fase3, Loop ligado

    public void Comecar() { Entrar(fase1); }

    public void IrParaFase3() { Sair(fase1, 0.9f); Entrar(fase3); }

    // no quadro 0 da derrota
    public void Parar() { Sair(fase1, 3f); Sair(fase3, 3f); }

    void Entrar(AudioSource a) { a.loop = true; a.volume = 0f; a.Play(); StartCoroutine(Volume(a, 1f, 0.12f, false)); }
    void Sair(AudioSource a, float s) { if (a.isPlaying) StartCoroutine(Volume(a, 0f, s, true)); }

    IEnumerator Volume(AudioSource a, float alvo, float segundos, bool parar)
    {
        float antes = a.volume;
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / segundos)
        {
            a.volume = Mathf.Lerp(antes, alvo, t);
            yield return null;
        }
        a.volume = alvo;
        if (parar) a.Stop();
    }
}
```

Nas músicas, deixe **Play On Awake** desligado, **Priority** em 0 e **Preload Audio Data** ligado.

## Créditos
**Obrigatório** (por causa da música). Ponha este texto na tela de créditos:

> Orchestral and choir samples: Sonatina Symphonic Orchestra, by Mattias Westlund and contributors, licensed under Creative Commons Sampling Plus 1.0 (https://creativecommons.org/licenses/sampling+/1.0/), modified for this game.

Essa licença permite usar a música no jogo, inclusive vendido. Ela não permite usar as gravações em propaganda de outra coisa que não seja a própria obra.

**Opcional** (efeitos sonoros, órgão, tambores e sinos da música). Todas as gravações usadas nos 24 efeitos são CC0, ou seja, domínio público: pode vender o jogo sem citar ninguém. Se quiser agradecer:

> Organ, drums and bells in the music, and sound effects, built from CC0 recordings: VSCO 2 CE and VCSL (Versilian Studios), Superpowers Asset Packs (Sparklin Labs), Sonic Pi samples, and freesound.org contributors.

### Origem das gravações do freesound.org (guarde como comprovante)
Os trechos vieram pela coleção ESC-50 (github.com/karolpiczak/ESC-50), cuja lista de licenças marca cada um destes como CC0. Usei só os marcados assim.

- Adam_N: http://www.freesound.org/people/Adam_N/sounds/164595/
- Adam_N: http://www.freesound.org/people/Adam_N/sounds/164594/
- Adam_N: http://www.freesound.org/people/Adam_N/sounds/164593/
- alienistcog: http://www.freesound.org/people/alienistcog/sounds/122763/
- C_Rogers: http://www.freesound.org/people/C_Rogers/sounds/203373/
- C_Rogers: http://www.freesound.org/people/C_Rogers/sounds/203374/
- chrscrwfrd18: http://www.freesound.org/people/chrscrwfrd18/sounds/156999/
- cidchili: http://www.freesound.org/people/cidchili/sounds/54962/
- Elfman-Rox: http://www.freesound.org/people/Elfman-Rox/sounds/156907/
- felix.blume: http://www.freesound.org/people/felix.blume/sounds/158746/
- felix.blume: http://www.freesound.org/people/felix.blume/sounds/163727/
- felix.blume: http://www.freesound.org/people/felix.blume/sounds/202111/
- kd_jack: http://www.freesound.org/people/kd_jack/sounds/261464/
- kijjaz: http://www.freesound.org/people/kijjaz/sounds/144891/
- kingsrow: http://www.freesound.org/people/kingsrow/sounds/181563/
- klangfabrik: http://www.freesound.org/people/klangfabrik/sounds/117504/
- klangfabrik: http://www.freesound.org/people/klangfabrik/sounds/117773/
- Konamiuss: http://www.freesound.org/people/Konamiuss/sounds/28005/
- lolamadeus: http://www.freesound.org/people/lolamadeus/sounds/194899/
- m1a2t3z4: http://www.freesound.org/people/m1a2t3z4/sounds/112213/
- mlsulli: http://www.freesound.org/people/mlsulli/sounds/234855/
- ngruber: http://www.freesound.org/people/ngruber/sounds/204777/
- odditonic: http://www.freesound.org/people/odditonic/sounds/194808/
- qubodup: http://www.freesound.org/people/qubodup/sounds/169907/
- ra_gun: http://www.freesound.org/people/ra_gun/sounds/81269/
- rafael45: http://www.freesound.org/people/rafael45/sounds/241846/
- RutgerMuller: http://www.freesound.org/people/RutgerMuller/sounds/155858/
- sagetyrtle: http://www.freesound.org/people/sagetyrtle/sounds/37226/
- SGAK: http://www.freesound.org/people/SGAK/sounds/87565/
- soundmary: http://www.freesound.org/people/soundmary/sounds/117627/
- soundmary: http://www.freesound.org/people/soundmary/sounds/117615/
- temawas: http://www.freesound.org/people/temawas/sounds/133047/
- toiletrolltube: http://www.freesound.org/people/toiletrolltube/sounds/174797/
- UncleSigmund: http://www.freesound.org/people/UncleSigmund/sounds/30709/
