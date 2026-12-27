# Boss Cavaleiro Caído: sprites para Unity (versão 2)

Substitui por completo a versão 1: canvas, pivot, nomes e ataques mudaram. Apague os sprites antigos antes de importar.

PNGs transparentes, um por quadro. Todos os quadros do boss têm 1652 x 1212 px e o MESMO pivot, então ele não pula ao trocar de animação. Os mesmos dados estão em animacoes.json, para ler por script.

## Importação
- Texture Type: Sprite (2D and UI). Sprite Mode: Single. Mesh Type: Tight. Max Size: 2048. Mip Maps: desligado.
- Pivot do boss: Custom, X 0.6416, Y 0.0569 (no chão, entre os pés).
- Pixels Per Unit: o mesmo em tudo, projéteis incluídos (ex.: 100).
- O boss olha para a ESQUERDA. Para virar, use flipX e espelhe hitboxes e origens.
- Use um Sprite Atlas por fase e carregue só a fase atual: são muitos quadros e pesam na memória.
- Tamanho pensado para 1080p.

## Animações
| Animação | Fases | Quadros | FPS | Loop | Eventos (quadro, a partir de 0) |
|---|---|---|---|---|---|
| idle | 1, 2, 3 | 32 | 12 | sim | - |
| andar | 1, 2, 3 | 32 | 24 | sim | - |
| frenesi | 1, 2, 3 | 66 | 24 | não | dano1_inicio = 10, dano1_fim = 13, dano2_inicio = 20, dano2_fim = 23, dano3_inicio = 35, dano3_fim = 38 |
| salto_1_preparo | 1, 2, 3 | 20 | 24 | não | sair_do_chao = 18 |
| salto_2_subida | 1, 2, 3 | 8 | 24 | sim | - |
| salto_3_queda | 1, 2, 3 | 8 | 24 | sim | - |
| salto_4_impacto | 1, 2, 3 | 46 | 24 | não | impacto = 2, dano_inicio = 1, dano_fim = 6 |
| investida_1_preparo | 1, 2, 3 | 36 | 24 | não | arrancada = 33 |
| investida_2_corrida | 1, 2, 3 | 14 | 24 | sim | dano = sempre |
| investida_3_freada | 1, 2, 3 | 36 | 24 | não | - |
| cuspe_triplo | 1, 2, 3 | 66 | 24 | não | projetil1 = 19, projetil2 = 30, projetil3 = 41 |
| onda_de_lamina | 1, 2, 3 | 46 | 24 | não | dano_inicio = 15, dano_fim = 19, lancar_onda = 17 |
| erupcao | 2, 3 | 68 | 24 | não | cravar = 20, tentaculos_saem = 24 |
| chicote_garra | 2, 3 | 52 | 24 | não | dano_inicio = 17, dano_fim = 31 |
| giro | 3 | 66 | 24 | não | dano_inicio = 13, dano_fim = 41 |
| intro_rugido | especial | 116 | 24 | não | sacudida = 43, rugido_inicio = 72, rugido_fim = 94 |
| transicao_1_para_2 | especial | 112 | 24 | não | troca_visual = 44, rugido_inicio = 71, rugido_fim = 92 |
| transicao_2_para_3 | especial | 120 | 24 | não | troca_visual = 56, rugido_inicio = 74, rugido_fim = 97 |
| derrota | especial | 132 | 24 | não | espada_cai = 30, afunda = 66, elmo_cai = 78 |

Todo ataque começa e termina na pose do idle da mesma fase. A derrota para no último quadro (elmo e espada no chão).
Os ataques se encaixam sem transição: use Transition Duration 0 no Animator.

## O que a Unity precisa mover
O sprite não anda sozinho. Mova o objeto assim (valores em pixels do sprite; divida pelo PPU):
- **andar**: 181 px/s. É a velocidade em que o pé apoiado não escorrega.
- **salto**: toque `salto_1_preparo` parado e tire do chão no fim dele. Subindo, `salto_2_subida` em loop. Descendo, `salto_3_queda` em loop. Ao tocar o chão, `salto_4_impacto`. Mire no X do jogador no momento em que sai do chão. No vídeo: cerca de 1,1 s no ar e 700 px de altura.
- **investida**: `investida_1_preparo` parado, `investida_2_corrida` em loop a cerca de 584 px/s, e `investida_3_freada` perdendo velocidade nos primeiros 9 quadros.
- **giro**: pode ficar parado ou avançar a cerca de 350 px/s entre os quadros 12 e 42.
- Os outros ataques já avançam dentro do sprite. Deixe o objeto parado.

## Colisão (pixels a partir do pivot, x direita, y para cima)
Valores sugeridos, ajuste ao testar.
- Corpo: centro -20 , 250; tamanho 300 , 500
- frenesi, hitbox1: centro -342 , 363; tamanho 803 , 726
- frenesi, hitbox2: centro -390 , 504; tamanho 895 , 935
- frenesi, hitbox3: centro -666 , 65; tamanho 579 , 131
- salto_3_queda, hitbox: centro -40 , 260; tamanho 420 , 480
- salto_4_impacto, hitbox: centro -180 , 110; tamanho 1000 , 220
- investida_2_corrida, hitbox: centro -60 , 210; tamanho 520 , 400
- cuspe_triplo, origem_projetil: -286 , 385
- onda_de_lamina, hitbox: centro -294 , 482; tamanho 930 , 964
- onda_de_lamina, origem_onda: -400 , 172
- erupcao, ponto_da_espada_no_chao: -379 , 0
- erupcao, hitbox: centro -379 , 90; tamanho 260 , 180
- chicote_garra, hitbox: centro -502 , 254; tamanho 559 , 480
- giro, hitbox: centro 0 , 230; tamanho 1080 , 330

## Projéteis (24 fps)
| Sprite | Quadros | Loop | Pivot X, Y |
|---|---|---|---|
| projetil_gosma_voo | 8 | sim | 0.3409 , 0.5066 |
| projetil_gosma_impacto | 10 | não | 0.5 , 0.1163 |
| tentaculo_chao_1_aviso | 12 | sim | 0.5 , 0.0648 |
| tentaculo_chao_2_sai | 10 | não | 0.5 , 0.0648 |
| tentaculo_chao_3_fica | 24 | sim | 0.5 , 0.0648 |
| tentaculo_chao_4_some | 8 | não | 0.5 , 0.0648 |
| onda_lamina_voo | 8 | sim | 0.3571 , 0.5 |
| onda_lamina_some | 8 | não | 0.3947 , 0.5 |

- **Gosma** (cuspe_triplo): 3 bolas em arco, cada uma caindo mais perto que a anterior. Voo em loop até o chão, depois impacto.
- **Onda de lâmina**: segue reta rente ao chão. Loop voo; toque "some" ao acertar algo.
- **Tentáculo do chão** (erupcao): aviso, sai, fica (loop), some. O dano começa no quadro 3 de "sai" e acaba quando "some" começa.

## Ataques por fase
- Fase 1: frenesi, salto, investida, cuspe triplo, onda de lâmina
- Fase 2: os da fase 1 + erupção e chicote de garra
- Fase 3: todos + giro

Os quadros têm o mesmo tempo nas 3 fases. Para dificultar, aumente a velocidade no Animator: 1.0, 1.15 e 1.3.
