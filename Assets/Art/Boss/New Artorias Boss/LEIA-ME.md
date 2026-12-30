# Boss Cavaleiro Caído: sprites para Unity (versão 3)

Substitui a versão 2. Os ataques antigos (frenesi, salto, investida, cuspe, chicote, giro, andar) saíram. O boss fica fixo num lado da arena.
A pose parada, a apresentação, as transições e a derrota são as mesmas de antes.
Os dados daqui também estão em animacoes.json.

## Importação
- Um PNG transparente por quadro. Sprite Mode: Single. Mesh Type: Tight. Max Size: 2048. Mip Maps: desligado.
- Pixels Per Unit: o MESMO em tudo (cavaleiro, lobo, efeitos). Tamanho pensado para 1080p.
- Pivot Custom, diferente por grupo:
  - Cavaleiro (Fase1, Fase2, Fase3, Especiais): X 0.6416, Y 0.0569 (no chão, entre os pés)
  - Lobo: X 0.0615, Y 0.0614 (no chão, na borda ESQUERDA da tela)
  - Efeitos: ver a tabela
- O cavaleiro olha para a ESQUERDA. Quando estiver do lado esquerdo, use flipX nele, na lâmina, nos cortes e na poça.
- Transition Duration 0 no Animator. Todo ataque começa e termina na pose parada da mesma fase.
- Distâncias abaixo em pixels do sprite, a partir do pivot do cavaleiro. Divida pelo PPU. "Frente" é o lado para onde ele olha.

## Cavaleiro
| Animação | Fases | Quadros | FPS | Loop | Eventos (quadro, a partir de 0) |
|---|---|---|---|---|---|
| idle | 1, 2, 3 | 32 | 12 | sim | - |
| espada_rasteira | 1, 2, 3 | 60 | 24 | não | aviso_no_chao = 4, lancar_lamina = 23 |
| corte_triplo | 1, 2, 3 | 70 | 24 | não | projetil_baixo = 11, projetil_medio = 26, projetil_alto = 40 |
| chuva_de_gosma | 1, 2, 3 | 84 | 24 | não | projetil1 = 22, projetil2 = 29, projetil3 = 36, projetil4 = 43, projetil5 = 50 |
| enfincar_espada | 1, 2, 3 | 92 | 24 | não | cravar = 20, espadas_avisam = 22, espadas_saem = 40, soltar = 73 |
| mergulho_1_desce | 2 | 36 | 24 | não | sumiu = 26 |
| mergulho_3_sobe | 2 | 46 | 24 | não | sai_do_chao = 7, aterrissa = 19 |
| intro_rugido | especial | 116 | 24 | não | sacudida = 43, rugido_inicio = 72, rugido_fim = 94 |
| transicao_1_para_2 | especial | 112 | 24 | não | troca_visual = 44, rugido_inicio = 71, rugido_fim = 92 |
| transicao_2_para_3 | especial | 120 | 24 | não | troca_visual = 56, rugido_inicio = 74, rugido_fim = 97 |
| derrota | especial | 132 | 24 | não | espada_cai = 30, afunda = 66, elmo_cai = 78 |

## Lobo
| Animação | Quadros | FPS | Loop | Eventos |
|---|---|---|---|---|
| lobo_idle | 32 | 12 | sim | - |
| lobo_1_invocacao | 76 | 24 | não | formado = 44, rosnado = 48 |
| lobo_2_rugido_empurra | 86 | 24 | não | ondas_inicio = 20, ondas_fim = 60 |
| lobo_3a_sobe | 38 | 24 | não | sumiu = 28 |
| lobo_3c_desce | 48 | 24 | não | aterrissa = 11 |
| lobo_4_uivo_escudo | 100 | 24 | não | uivo_inicio = 24, escudo_surge = 34, uivo_fim = 76 |
| lobo_5_some | 56 | 24 | não | sumiu = 50 |

## Efeitos (24 fps)
| Sprite | Pasta | Quadros | Loop | Pivot X, Y |
|---|---|---|---|---|
| lamina_rasteira_1_aviso | Projeteis | 12 | sim | 0.978 , 0.2273 |
| lamina_rasteira_2_corta | Projeteis | 18 | não | 0.978 , 0.2273 |
| corte_sombrio_voo | Projeteis | 8 | sim | 0.4 , 0.5 |
| corte_sombrio_some | Projeteis | 8 | não | 0.4444 , 0.5 |
| projetil_gosma_voo | Projeteis | 8 | sim | 0.3409 , 0.5066 |
| projetil_gosma_impacto | Projeteis | 10 | não | 0.5 , 0.1163 |
| espada_sombria_a_1_aviso | Projeteis | 12 | sim | 0.5 , 0.0667 |
| espada_sombria_a_2_sai | Projeteis | 9 | não | 0.5 , 0.0667 |
| espada_sombria_a_3_fica | Projeteis | 16 | sim | 0.5 , 0.0667 |
| espada_sombria_a_4_some | Projeteis | 10 | não | 0.5 , 0.0667 |
| espada_sombria_b_1_aviso | Projeteis | 12 | sim | 0.5 , 0.0667 |
| espada_sombria_b_2_sai | Projeteis | 9 | não | 0.5 , 0.0667 |
| espada_sombria_b_3_fica | Projeteis | 16 | sim | 0.5 , 0.0667 |
| espada_sombria_b_4_some | Projeteis | 10 | não | 0.5 , 0.0667 |
| espada_sombria_c_1_aviso | Projeteis | 12 | sim | 0.5 , 0.0667 |
| espada_sombria_c_2_sai | Projeteis | 9 | não | 0.5 , 0.0667 |
| espada_sombria_c_3_fica | Projeteis | 16 | sim | 0.5 , 0.0667 |
| espada_sombria_c_4_some | Projeteis | 10 | não | 0.5 , 0.0667 |
| mergulho_2_poca_andando | Projeteis | 8 | sim | 0.4783 , 0.25 |
| onda_sonora | Lobo | 8 | sim | 0.6538 , 0.5 |
| lobo_3b_pata_1_aviso | Lobo | 16 | sim | 0.5 , 0.0614 |
| lobo_3b_pata_2_golpe | Lobo | 30 | não | 0.5 , 0.0614 |
| lobo_3b_pata_3_sobe | Lobo | 14 | não | 0.5 , 0.0614 |
| escudo_1_surge | Escudo | 14 | não | 0.5 , 0.5 |
| escudo_2_inteiro | Escudo | 16 | sim | 0.5 , 0.5 |
| escudo_3_primeiro_tiro | Escudo | 7 | não | 0.5 , 0.5 |
| escudo_4_trincado | Escudo | 16 | sim | 0.5 , 0.5 |
| escudo_5_segundo_tiro | Escudo | 7 | não | 0.5 , 0.5 |
| escudo_6_quase_quebrando | Escudo | 16 | sim | 0.5 , 0.5 |
| escudo_7_quebra | Escudo | 16 | não | 0.5 , 0.5 |

# Como montar cada golpe

## Fase 1
**1.1 espada_rasteira** (cobre a arena, o jogador pula)
- Posição da lâmina: 244 px à frente, no chão, desenhada ATRÁS do cavaleiro.
- Quadro 4: `lamina_rasteira_1_aviso` em loop. Quadro 23: troca por `lamina_rasteira_2_corta`.
- Dano: quadros 1 a 9 da `2_corta`. Altura de dano sugerida: 75 px. Comprimento: 1750 px.

**1.2 corte_triplo** (3 projéteis em alturas diferentes)
- `corte_sombrio_voo` nos quadros 11, 26 e 40, saindo 373 px à frente.
- Altura do centro: 84, 244 e 406 px. Velocidade: cerca de 500 px/s, em linha reta.
- Ao acertar algo, `corte_sombrio_some`.

**1.3 chuva_de_gosma** (5 projéteis pelo capacete)
- `projetil_gosma_voo` nos quadros 22, 29, 36, 43 e 50, saindo de 84 px ATRÁS do pivot, a 626 px de altura (a boca do elmo, com a cabeça jogada para trás).
- Sobe e cai em arco perto do jogador, em cerca de 1,9 s. Alvos sugeridos: X do jogador em -245, -115, +15, +155 e +290 px, em ordem aleatória.
- O sprite aponta para a ESQUERDA. Gire conforme a direção do movimento. No chão, `projetil_gosma_impacto`.

**1.4 enfincar_espada** (espadas do chão, posição aleatória)
- As espadas são sprites separados, em 3 modelos: a (média), b (curta), c (longa). Sorteie um para cada posição.
- Divida a arena em casas de 150 px, a partir de 420 px à frente do cavaleiro.
- Padrão: 2 espadas, 1 vão, 2 espadas, 1 vão. Sorteie onde começa: `casa % 3 == sorteio` é vão, com sorteio de 0 a 2.
- Quadro 22: `1_aviso` em loop nas casas com espada. Quadro 42: `2_sai`, depois `3_fica` em loop. Quadro 70: `4_some`.
- Dano: do quadro 1 da `2_sai` até começar a `4_some`. Largura de dano sugerida: 70 px.

## Fase 2
- Mesmos 4 golpes, na pasta Fase2. Mais rápido: Animator Speed 1.25. Os eventos no Animator acompanham a velocidade.
- **Trocar de lado:** `mergulho_1_desce`, depois esconda o cavaleiro e mova `mergulho_2_poca_andando` até o outro lado (cerca de 800 px/s), vire o flipX e toque `mergulho_3_sobe` lá. Sem colisão de corpo entre `sumiu` e `sai_do_chao`.
- A poça foi desenhada indo para a ESQUERDA.

## Fase 3
1. Se ele estiver na esquerda, faça a troca de lado primeiro.
2. Na direita, toque `transicao_2_para_3`. No quadro 60, comece `lobo_1_invocacao` na borda esquerda. Depois, `lobo_idle`.
3. O cavaleiro fica fixo na direita e pode usar os 4 golpes da pasta Fase3 junto com o lobo.
O lobo ocupa cerca de 690 px a partir da borda esquerda. Deixe-o atrás do jogador e sem colisão de corpo.

**3.1 lobo_2_rugido_empurra**
- Quadros 20 a 60: empurre o jogador para a DIREITA (sugestão: 200 px/s, menos que a corrida dele).
- `onda_sonora` a cada 7 quadros, da boca do lobo (X 536, Y 487 do pivot do lobo), a cerca de 525 px/s. Escala de 0.35 a 1.3 e transparência caindo no fim. É só visual.

**3.2 pata**
- `lobo_3a_sobe`: ele some no alto. Depois `lobo_3b_pata_1_aviso` em loop na posição do jogador. Siga o jogador e TRAVE a posição uns 0,4 s antes do golpe.
- `lobo_3b_pata_2_golpe` no mesmo ponto: bate no quadro 4. Dano nos quadros 3 a 7, com 340 px de largura. Depois `lobo_3b_pata_3_sobe`.
- `lobo_3c_desce` para o lobo voltar.

**3.3 lobo_4_uivo_escudo** (aguenta 3 tiros)
- Centro do escudo no cavaleiro: 32 px à frente, 382 px de altura. Raio: 380 px. Desenhe NA FRENTE dele.
- Quadro 34 do uivo: `escudo_1_surge`, depois `escudo_2_inteiro` em loop.
- 1º tiro: `escudo_3_primeiro_tiro`, depois `escudo_4_trincado`. 2º tiro: `escudo_5_segundo_tiro`, depois `escudo_6_quase_quebrando`. 3º tiro: `escudo_7_quebra`.
- Com o escudo ativo, o boss não perde vida.

## Derrota
`derrota` no cavaleiro e, 10 quadros depois, `lobo_5_some`. Destrua escudo e projéteis ativos.

## Memória
Carregue por fase com Sprite Atlas. Lobo e Escudo só são usados na fase 3.
