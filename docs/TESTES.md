# Roteiros de teste (manual)

Rodar sempre pelo `Build\AbsoluteBasketball.exe`. Os mais recentes ficam no topo.

---

## v0.47 — versão Linux

1. **Windows (você):** abra o `Build\AbsoluteBasketball.exe` e jogue uma partida rápida: tem que funcionar igual à v0.46 (nada mudou no jogo).
2. **Steam no Windows:** com a Steam aberta, abra Online: a parte da Steam aparece normal (criar lobby/convidar).
3. **Linux (amigo):** baixe `AbsoluteBasketball-linux.tar.gz` da release v0.47, extraia (`tar -xzf AbsoluteBasketball-linux.tar.gz`) e rode `AbsoluteBasketball/AbsoluteBasketball.sh`. O menu tem que abrir com som.
4. **Linux, offline:** uma partida contra bots, com controle e com teclado/mouse; teste tela cheia nas Configurações.
5. **Linux, online pela Steam:** com a Steam aberta no Linux, entre no lobby que você criar no Windows (convite ou código) e joguem uma partida. Se a Steam não aparecer, teste pelo IP direto.
6. **Atualizar no Linux:** quando sair a v0.48, o botão "Atualizar" do menu tem que baixar e reabrir o jogo sozinho.

---

## v0.46 — câmera na borda, Duelo

1. **Câmera:** vá até a lateral da quadra (perto da arquibancada), fique de costas para ela e olhe bem para cima: a câmera chega mais perto de você em vez de entrar na arquibancada (antes a tela ficava tampada). Teste também perto dos postes de luz dos cantos.
2. **Duelo (Bolt):** jogue vários Duelos, como Bolt e como alvo, e leve até as rodadas rápidas do fim: apertando com o ponteiro dentro da zona, conta como acerto. Online, peça ao amigo para testar como alvo e como Bolt.
3. A zona do Duelo não fica mais minúscula no fim (mínimo de 0,035 s).
4. Online: os dois na v0.46.

---

## v0.45 — Muralha, ícone da Investida, recargas

1. **Muralha de Aço:** com ela de pé, **entre** na área de 3 com a bola → a bola cai para **dentro**; **saia** da área de 3 com a bola → a bola cai para **fora**. Nos dois casos, 1 s sem poder pegá-la.
2. Ícone novo da **Investida** (seta prateada com linhas de velocidade e um estouro na ponta).
3. **Drible Relâmpago** (Bolt): recarga **30 s**.
4. **Arremesso Arriscado** (Luck): recarga **35 s**.
5. **Impulso Descuidado** (Luck): **85%** de chance de dar certo e recarga de **15 s**.
6. Online: os dois na v0.45.

---

## v0.44 — trevo vermelho, ícone da Aposta Certeira, Muralha

1. **Aposta Certeira:** aposte num **adversário** → o trevo em cima dele fica **vermelho** (80% de zerar). Aposte em você ou num aliado → **verde** (80% de dobrar). Todo mundo vê a mesma cor.
2. Recarga da Aposta Certeira: **60 s**.
3. Ícone novo da Aposta Certeira (ficha verde com "2x"); a ult Sorte Infinita continua com o trevo.
4. **Muralha de Aço:** recarga **40 s**. Entre pela linha de 3 com a bola e a muralha de pé: a bola cai **para dentro** da área de 3 — dá para pegá-la de novo depois de 1 s e fazer a cesta lá de dentro. Saindo com a bola, ela também fica do lado de dentro.
5. Online: os dois na v0.44.

---

## v0.43 — Aposta Certeira, Muralha que derruba a bola, cesta de 3 pela posição no chão

1. **Luck — Aposta Certeira (2)** (substitui o "Não me Decepciona"): o menu agora mostra **todo mundo**, inclusive você e os aliados. Escolha alguém: aparece um **trevo verde na cabeça dele para todos**, até ele fazer uma cesta.
2. Aposte num **aliado ou em você**: a próxima cesta dele tem 80% de chance de valer **o dobro** ("Aposta: ... valeu o dobro") e 20% de **não valer nada** ("+0").
3. Aposte num **adversário**: só 20% de chance de dobrar e 80% de zerar.
4. Com algum adversário de trevo, a habilidade não abre o menu (nem para escolher aliado). Cestas das cutscenes de ultimate não usam a aposta.
5. **Muralha de Aço:** recarga **35 s**. Com a muralha de pé, entre (ou saia) pela linha de 3 do Iron **com a bola**, andando ou pulando: a bola **cai na hora** e você não pode pegá-la de volta por 1 s.
6. **Investida:** quem é atropelado fica atordoado **5 s**.
7. **Cesta de 3:** pule de fora da linha de 3, caia lá dentro e arremesse no ar: vale **3** (conta onde você pisou pela última vez). O contrário (pular de dentro e arremessar por cima da linha) vale 2.
8. **One num 1x1** (time adversário com 1 jogador): Abdução dura **2 s** e recarrega em **50 s**; Maldição deixa o alvo com **50%** dos atributos (em 2x2 ou mais continua 70%, 3 s e 40 s).
9. **Duelo online:** peça ao amigo para testar o Duelo de novo, tanto como Bolt quanto como alvo, e várias vezes seguidas: acertando o skill check, ele não pode mais perder.
10. Online: os dois na v0.43.

---

## v0.42 — ajustes do One (e Muralha do Iron)

1. **Maldição:** dura **15 s**, recarga **40 s**, o alvo fica com **70%** dos atributos (antes 50%). Cesta de 2 do amaldiçoado vale 1; **lance livre continua valendo 1**.
2. **Realm:** dura **3 s** (antes 4) e recarrega em **25 s** (antes 35).
3. **Abdução:** dura **3 s** e recarrega em **40 s**. Abduza alguém: **nem os aliados dele o veem** agora.
4. Abduzir quem já está no Realm (outro One no Realm, ou alguém abduzido) não funciona; estando no seu Realm, você ainda abduz quem está fora.
5. **Domínio das Sombras:** dura **20 s**. Durante ele (de qualquer time): Realm, Abdução e outro Domínio não funcionam. Estando no seu Realm, a ult também não sai.
6. Com o One adversário no Realm ou no Domínio, **o anel do chão dele também some** (antes ficava aparecendo, principalmente depois de trocar de personagem no modo de teste).
7. **Bots no seu Domínio:** eles não veem você nem seus aliados — não marcam vocês, não tentam bloquear seus arremessos e, se você está com a bola, só ficam na zona e às vezes dão um bote às cegas na bola. Também não te escolhem como alvo de habilidades (e o menu de alvo só mostra quem você vê).
8. Ícone do Domínio das Sombras novo (orbe escura com dois olhos).
9. Expressão **Sorriso sinistro** (também é a cara na tela de escolha): olhos semicerrados, sobrancelhas em V e sorriso torto.
10. **Iron:** recarga da Muralha de Aço **45 s** (antes 40).

---

## v0.41 — 5º personagem: One

Escolha o **One** (roxo) na tela de personagem. Para testar sem esperar recargas, use uma partida de **teste** (trapaças: "Sem recarga").
1. **Visual:** cabelo preto bagunçado, capa preta com forro roxo e gola alta, gema roxa no peito, runas roxas na túnica, botas roxas. Roda de expressões (Q / B): Calmo, Focado, Sorriso sinistro, Olhar frio (olhos brilhando), Risada sombria, Surpreso.
2. **(1) Realm** (só sem a bola): a tela fica escura e roxa, você fica 20% mais rápido e vê todo mundo transparente. Atravesse um jogador andando: passa por dentro. Passe perto da bola solta: não pega.
3. Saia do Realm de cada jeito: apertando **1** de novo, **pulando** (o pulo acontece) e **tentando roubar** (o roubo acontece). Sem apertar nada, sai sozinho em 4 s. A recarga (35 s) começa só quando sai.
4. Saia do Realm em cima de alguém: você é empurrado só o bastante para fora (o outro não é jogado longe).
5. Com um amigo online (ou olhando os bots): o **adversário não te vê** no Realm; o **aliado** te vê transparente.
6. **(2) Abdução:** olhe para um jogador sem a bola a até 5 m (o anel dele no chão fica claro) e aperte **2**: ele some em partículas roxas por 4 s. Abduzido, ele só anda e corre (nada de pular, roubar, passar ou habilidades), não vê ninguém de fora e não pega a bola. Em quem está com a bola não funciona.
7. Abduza alguém estando no seu Realm: vocês dois se veem normalmente.
8. **(3) Maldição:** abre o menu de alvo; escolha um adversário. Caveirinha em cima dele (todo mundo vê) por 20 s: ele fica bem mais lento (metade dos atributos) e a cesta dele vale **1 ponto a menos** (de 2 = 1).
9. **Ultimate — Domínio das Sombras (4):** cena com os olhos do One brilhando e uma sombra roxa saindo dos pés e engolindo a quadra inteira. Depois, por 25 s: tela levemente roxa para todos, o One mais rápido, e o **time adversário não vê ninguém do time do One** (só a bola, que parece flutuar), fica 20% mais fraco e as recargas e a barra da ult dele andam pela metade.
10. Bots com o One usam as habilidades sozinhos (Maldição em quem marca/ataca, Abdução, Realm para chegar em quem tem a bola, ult).
11. Online: os dois na v0.41 (protocolo novo).

---

## v0.40 — arremesso sai mais cedo

1. Aperte e solte o arremesso bem rápido: agora ele sai **0,5 s** depois do aperto (antes 0,8 s). Segurando mais, sai ao soltar, como antes.
2. No pulo: soltando cedo, arremessa no ar ao completar os 0,5 s.

---

## v0.39 — arremesso com tempo mínimo, Iron ajustado

1. **Arremesso (todos):** aperte e solte o arremesso bem rápido: o jogador continua mirando (véu vermelho na bola crescendo) e o arremesso só sai **0,8 s** depois do aperto. Segurando mais que isso, sai ao soltar, como antes. O automático continua em 1,5 s.
2. **Arremesso no pulo:** pulando e soltando no ar antes dos 0,8 s, ele arremessa no ar quando completar; se pousar antes, continua mirando no chão (sem travar no pouso) e arremessa quando completar.
3. **Investida do Iron:** dura **2 s** (antes 3) e quem é atropelado fica atordoado **4 s** (antes 3).
4. **Indestrutível:** as recargas das habilidades do Iron **correm 15% mais rápido** enquanto a ult está ativa (o número da recarga desce mais depressa). A recarga em si não é mais encurtada ao usar.
5. **Indestrutível contra tudo:** com a ult, a Investida de um Iron adversário passa por você sem atropelar nem empurrar (antes a física te arrastava junto); a bola que você lança atravessa a Muralha de Aço adversária; o Arranha-Céu do Bolt não tem a área de bloqueio maior contra os seus arremessos.
6. Online: os dois na v0.39.

---

## v0.38 — ajustes do Iron e do "Não me Decepciona"

1. **Investida do Iron:** já sai com um impulso (mais rápida que ele correndo) e continua acelerando. A direção segue a **câmera** (vira mais que antes); os botões de movimento não fazem nada durante ela.
2. **Indestrutível:** dura **30 s** (antes 20).
3. Durante o Indestrutível, as habilidades que o Iron usar ficam com a recarga **15% menor** (ex.: Muralha 40 s → 34 s).
4. Durante o Indestrutível, pular na frente de uma **enterrada** adversária não é falta: a enterrada é bloqueada e o Iron fica com a bola.
5. Tentar roubar o Iron driblando na ult **não** atordoa mais (só a penalidade normal do roubo errado).
6. **Não me Decepciona (Luck):** se o alvo **não** fizer cesta nos 5 s, aparece um brilho dourado em volta dele e a **próxima cesta dele vale o dobro** (para o time dele), com aviso na tela quando acontecer. Se ele fizer a cesta dentro dos 5 s, continua indo para o time do Luck.
7. Online: os dois na v0.38.

---

## v0.37 — novo personagem: Iron

Escolha o **Iron** (cavaleiro de armadura) em "Personagem". Para testar com calma use o **modo de teste** (Sem recarga, bots).
1. **Visual:** armadura prateada com faixa clara, ombreiras, gibão marrom acolchoado, cinto com fivela, joelheiras, botas marrons com biqueira de aço, manoplas redondas, cabelo raspado e cicatriz na sobrancelha. Roda de expressões (Q/B): Severo, Focado, Meio sorriso, Bravo, Grito de guerra, Surpreso.
2. **Estrelas:** Velocidade 1, Agilidade 2, Estamina 4, Precisão 3, Salto 5 (escolha de personagem / Informações → Iron).
3. **(1) Muralha de Aço:** aparece na hora uma parede prateada meio transparente, bem alta, em cima da linha de 3 inteira do **seu** lado (arco + cantos retos até o fim da quadra), com um som metálico. Arremessos e passes de fora batem nela e voltam (som de "klang"); jogadores atravessam (até com a bola); quem entrar com a bola arremessa de dentro normalmente. Some em 5 s. Recarga 40 s. A prévia da trajetória também mostra a bola batendo na parede.
4. **(2) Pancada:** com um adversário a até 3 m, o anel do chão dele fica claro na sua tela; aperte e o Iron dá uma pancada de cima na cabeça dele ("bonk" + estrelinhas), que fica atordoado 3 s. Funciona com você segurando a bola (bate com a mão livre); **não** funciona em quem está com a bola (ícone apagado). Recarga 30 s.
5. **(3) Investida (sem a bola):** o Iron dispara para a frente, começa devagar e acelera; andando para os lados ele vira um pouco. Quem estiver no caminho (até aliados) é jogado para o lado e fica atordoado 3 s; quem tinha a bola a deixa cair. Durante a investida ele não pega a bola. Fim: depois de 3 s ele fica **cansado** (curvado com as mãos nos joelhos) por 2 s; se bater numa parede/limite da quadra, faz "klang" e fica **atordoado** (estrelinhas) por 2 s. Recarga 40 s.
6. **Ultimate — Indestrutível:** na 1ª ativação o jogo congela ~2 s: uma **bigorna cai na cabeça do Iron**, faz "KLANG" e quica para longe; ele nem pisca e depois solta um grito de guerra. Depois, por 20 s: partículas prateadas em volta, mais rápido (como 3 estrelas), estamina não acaba, e as habilidades dos adversários não pegam nele (Presença do King, Drible Perfeito, Não me Decepciona/Impulso do Luck, Drible Relâmpago/Swap/Arranha-Céu/Duelo do Bolt, Pancada/Investida de outro Iron — ele nem aparece no menu de alvo).
7. Na ult: quem tentar roubar a bola dele enquanto ele dribla fica atordoado 1 s (além da penalidade normal). Pulando na frente de um arremesso adversário, o Iron **pega a bola no ar** (em vez de só rebater) e ninguém consegue roubar até ele pousar e poder driblar.
8. **Bots:** um bot Iron usa a muralha quando você vai arremessar de fora, dá pancadas e investidas, e usa a ult. Bots adversários não arremessam de fora com a muralha de pé (entram com a bola).
9. **Online:** o amigo vê a muralha, a investida, o cansaço, a pancada e a cena da bigorna. Os dois precisam estar na v0.37.
10. Valores novos na aba **Iron** do artifact de tuning.

---

## v0.36 — cena da Sorte Infinita com dados

1. Use a ultimate do Luck (1ª vez): o jogo congela ~2 s. O Luck joga dois dados para o alto (som de dados quando caem), eles giram no ar e caem na frente dele com o **6 e 6** para cima; ele comemora (clarão verde e um "plim"). Não aparece mais a bola girando, mesmo se ele estiver com ela.
2. As apostas (apertar a ultimate de novo durante o modo) continuam sem cena.
3. Online: o amigo vê a mesma cena.

---

## v0.35 — pose da ultimate do Luck

1. Jogue de Luck e use a ultimate (Sorte Infinita) pela 1ª vez: o jogo congela ~1,6 s, a câmera vai para a frente do Luck comemorando (se estiver com a bola, ela gira acima dele) e aparece "SORTE INFINITA" em verde. Depois o jogo volta exatamente de onde parou (os outros jogadores e a bola não se mexem durante a pose).
2. Aperte a ultimate de novo durante o modo (as apostas): **não** tem pose, a aposta é na hora.
3. O tempo do modo (12 s) só começa a contar depois da pose.
4. Online: o amigo também vê a pose quando você usa (e vice-versa). Os dois precisam estar na v0.35.
5. Contra bots Luck: a pose aparece quando o bot usa a ultimate.

---

## v0.34 — skill checks da ult do King mais apertados

1. **Sua Derrota é Absoluta:** janelas certas menores. 1º (drible) 0,08 s, 2º (bloqueio) 0,065 s, último (arremesso) 0,04 s. A zona colorida do anel fica mais estreita, principalmente no último. Confira também em Informações / no artifact.

---

## v0.33 — skill check do bloqueio na ult do King, Não me Decepciona 5 s, partículas no Drible Perfeito

1. **Escolha de personagem e Informações:** embaixo do nome não aparece mais a frase de descrição (ex.: "Precisão absoluta...").
2. **Sua Derrota é Absoluta (King) — agora com 3 skill checks:** 1º no drible (igual), **2º quando o adversário pula para bloquear** (o pulo dele fica em câmera lenta e chega no alto junto com a zona certa; um pouco mais difícil que o 1º), 3º no arremesso depois do giro (um pouquinho mais difícil que antes).
   - Erre o 2º: o King tenta arremessar, toma o toco (clarão vermelho, a bola é rebatida para o lado), a cutscene acaba e a rodada recomeça com a bola do adversário.
   - Acerte o 2º: a cutscene segue normal (giro em volta do defensor e último skill check).
3. **Não me Decepciona (Luck):** dura 5 s (a barrinha da habilidade esvazia em 5 s).
4. **Drible Perfeito (King):** em vez de fogo realista, saem quadradinhos vermelhos girando e subindo da bola (partículas estilizadas, bem vermelhas).

---

## v0.32 — cenário novo, bola "voando", véu de carga preciso, menu local, ajustes

1. **Cenário:** em volta da quadra agora tem arquibancadas (assentos azuis de um lado, laranja do outro), postes de luz nos cantos, palmeiras, moitas e pedras; atrás das cestas, guarda-sóis com espreguiçadeiras e pranchas de surfe; num dos fundos, o mar com ondas e espuma e uma torre de salva-vidas. A areia tem variação de cor.
2. **Bola voando depois do arremesso:** a causa mais provável era a Presença Implacável (os bots King usam): o arremesso de quem estava perto era refeito inteiro mirando no aro — de longe ou para outro lado, a bola saía num arco enorme. Agora ela só desvia a direção. Jogue contra um King e arremesse perto dele (de perto e de longe): a bola erra pelo lado, sem voar.
3. **Véu de carga:** o disco vermelho cresce em ritmo constante e só cobre a bola inteira no instante em que sai o arremesso automático; a borda da onda é clara e fácil de ver.
4. **Trapaças → "Sem recarga (só você)":** vale só para quem ligou (online, cada um liga o seu).
5. **Duelo:** os skill checks não mostram mais verde/vermelho de acerto/erro (só o anel enquanto roda).
6. **Estrelas:** a Precisão muda menos o alcance do arremesso (passo próprio de 3,5% por estrela; passes continuam iguais).
7. **Drible Perfeito do King:** em vez da esfera vermelha, sai fogo vermelho/laranja da bola.
8. **Jogar (local):** dois cartões lado a lado (Partida | Jogadores), com o texto de ajuda mudando conforme Bots/Bonecos.

---

## v0.31 — balanceamento aplicado de verdade, carga do arremesso na bola, corrida que travava, confirmação ao sair

**Atenção:** o balanceamento da v0.29 "não aplicava" porque o `Build	uning.json` (salvo do artifact) guardava os valores antigos e
sobrepunha os padrões novos. Ele foi renomeado para `tuning.old.json`. A partir de agora o jogo grava também um
`tuning.defaults.json`: em versões novas, todo valor que você não mexeu segue o padrão novo sozinho.

1. Valores (confira em Informações → abas dos personagens): Olho do Rei 25 s e alcance 1,6× **limitado a meia quadra**; Presença 35 s; Drible Relâmpago atordoa 1 s; Swap 45 s; arremesso automático em 1,5 s; Não me Decepciona dura 7 s e recarrega em 50 s; Sorte Infinita 12 s; Impulso Descuidado 12 s; ultimate enche em 205 s, bônus menores; ult do King 4, Duelo 6.
2. Segure o arremesso: um véu vermelho aparece no meio da bola e cresce até cobrir a bola toda — quando cobre, sai o arremesso automático (1,5 s). Online, todo mundo vê na bola de quem está carregando.
3. Corrida: jogando no teclado com um controle conectado, o personagem não deve mais correr sozinho (o gatilho esquerdo do controle só vale quando você está usando o controle). Com "Corrida: alternar" ligado, a corrida desliga quando a estamina acaba.
4. Bolt (2) Swap em alguém carregando um arremesso: ele continua carregando, só que no lugar novo (a linha da trajetória muda).
5. "Sair" no menu principal, "Sair para o menu"/"Encerrar partida online" na pausa, "Menu principal"/"Sair" no fim da partida e "Sair do lobby": abre "Tem certeza?" com Cancelar (selecionado) e Sair. Esc cancela.
6. O conserto do botão "Atualizar" da v0.30 (outro chat) também vai nesta release.

---

## v0.30 — botão "Atualizar" consertado

O botão nunca instalava (desde a v0.12): o jogo fechava e o instalador morria em silêncio. **Quem está na v0.29 ou antes precisa baixar a v0.30 à mão uma vez** (Releases no GitHub, extrair por cima); depois disso o botão funciona.

1. Com a v0.30 instalada, espere sair uma versão nova (v0.31) e clique em "Atualizar" no menu.
2. O jogo deve fechar, abrir uma janela azul "Atualizando Absolute Basketball para a v…" (Extraindo / Copiando / Pronto) e reabrir sozinho.
3. No menu, a versão no canto deve ser a nova e o botão não deve mais oferecer atualização.
4. Se der erro: a janela azul mostra a mensagem por 8 s; mande o arquivo `%TEMP%\AbsoluteBasketball-update.log`.


## v0.29 — estamina nova, menus online organizados, jogar de novo online, balanceamento

1. Na partida: a estamina é uma barra arredondada mais embaixo (acima dos ícones das habilidades), com um raiozinho no começo; fica laranja/vermelha quando está acabando e pisca quando não dá para correr; ao gastar, um rastro claro some devagar. As cargas de drible são bolinhas de basquete à direita; a que está recarregando enche como relógio; driblando, um contorno dourado pisca em volta delas.
2. Menu Online: dois cartões lado a lado (Pela Steam | IP direto), botões com a mesma largura, campos alinhados; Voltar e o status embaixo. Lobby: Times | Partida (| Convidar amigos pela Steam) lado a lado, "Entrar neste time" no pé de cada time, botões numa barra embaixo (★ = host).
3. **Online, "Jogar de novo"** no fim da partida: o amigo tem que conseguir se mexer e jogar normalmente (antes ficava travado). Testem 2 vezes seguidas.
4. Duelo: o raio entre os olhos é uma linha fina (ciano → laranja) e no meio um brilho pequeno com faíscas curtas. Os skill checks aceleram, mas a zona amarela **não cresce** mais (fica do mesmo tamanho); o mais rápido ficou um pouco mais rápido. A cesta do Duelo vale 6.
5. "Não me Decepciona": a linha de baixo agora só diz "A cesta de X foi para o time Y".
6. Arranha-Céu: bloqueia um pouco menos para os lados (não parece mais que a bola bateu no ar).
7. Valores: ultimate enche sozinha em 205 s (antes 225) e os bônus diminuíram (toco 0,06, passe 0,025, roubo 0,06, cesta 0,12, enterrada 0,17); Olho do Rei 25 s e alcance 1,9×; Presença 35 s; ult do King 4 pontos; Impulso Descuidado 80% de dar certo; Sorte Infinita 15 s; Drible Relâmpago 25 s; Arremesso Arriscado 30 s.

---

## v0.28 — correções

1. Luck (2) "Não me Decepciona" com só 1 adversário em quadra (ex.: Jogar local com 1 adversário): o painel fica largo o bastante — título, "Clique no adversário escolhido" e a dica de baixo ficam dentro dele.
2. King ult (Sua Derrota é Absoluta): depois de acertar o 1º skill check (passa pelo defensor) e no giro em volta do bloqueio não toca mais o "vooosh". Os outros sons (entrada, impacto, cesta) continuam.

---

## v0.27 — menus novos, modo de teste com trapaças, ajustes nas habilidades e valores do seu artifact

**Menus e visual**
1. Menu principal: fundo novo (céu com sol, nuvens andando, quadra em perspectiva, bola grande girando atrás). Botões com relevo e cores (Jogar verde, Personagens roxo, Sair vermelho); passar o mouse faz um "tic", clicar faz um "clique".
2. Jogar (local), Online, Lobby, Configurações, escolha de personagem: tudo no mesmo estilo (painéis com sombra, listas e campos claros, sliders redondos).
3. **Informações** agora é um botão no menu principal e no menu de pausa (não está mais nas Configurações). Abas: Controles, King, Luck, Bolt (na pausa abre na aba do seu personagem).
4. Na partida, segure o arremesso: a linha da trajetória agora é de pontinhos dourados→laranja que andam devagar, ficam menores no fim, e um anel marca onde a bola bate.
5. Nomes: bots e bonecos se chamam pelo personagem ("Bolt", "Luck"...). Dois iguais no mesmo time: "Bolt" e "Bolt 2". Online, humanos aparecem com o nick (Steam). Offline seu nick da Steam é usado (só aparece no menu de alvo/trapaças).

**Modo de teste** (Jogar (local) → Modo: "Teste (infinita + trapaças)"; online: no lobby, Modo)
6. O placar mostra TESTE, não tem relógio nem vencedor (passa de 21 sem acabar).
7. Pausa (Esc) → **Trapaças**: trocar seu personagem (King/Luck/Bolt), recarregar suas habilidades + ultimate, recarregar de todos, pegar a bola, zerar o placar, "Sem recarga" e "Estamina infinita".
8. Lista de jogadores: trocar o personagem de cada bot (o visual troca na hora e o nome acompanha), recarregar, remover bot; "+ Adicionar bot" com time e personagem (até 12 jogadores).
9. Online (host + amigo, os dois com a v0.27): o amigo também abre Trapaças e os pedidos funcionam (bot adicionado/removido aparece/some para os dois; troca de personagem aparece para os dois).

**Habilidades**
10. King (2) Presença: com ela ativa, um adversário perto que começar uma **enterrada** não tem skill check e erra (borda vermelha na tela dele).
11. Luck (2) Não me Decepciona: abre um painel com o cursor do mouse — clique no adversário (Esc/botão direito/Cancelar fecha; no controle ←→ e arremesso). O trevo verde aparece só para o seu time; jogando do outro lado (online) você NÃO vê o trevo. Quando o alvo faz cesta: "+N TIME!" + linha verde "NÃO ME DECEPCIONA! A cesta de X foi para o time Y" e efeito dourado/verde no aro, para todos.
12. Luck (3) Impulso: som novo ("fuump" com brilhinho).
13. Bolt (1) Drible Relâmpago: impulso reto, atravessando o adversário, com um rastro de raio fino no caminho.
14. Bolt (2) Swap: troca na hora ao apertar. Enquanto o Swap está pronto, quem seria trocado fica com o **anel do chão bem mais claro e maior** (só na sua tela).
15. Bolt (3) Arranha-Céu: pega qualquer arremesso que um pulo normal pegaria (mesmo estando bem mais alto) e mais.
16. Bolt ult (Duelo): ícone novo (duas espadas cruzadas com raio). Raio entre os olhos mais fino, cores suaves, sem a linha branca tremendo no meio. Enterrada final: a bola e as mãos chegam por cima do aro (não atravessam).
17. Duelo entre dois bots: a troca de skill checks dura no máximo 5 s, depois um dos dois erra.
18. Ultimate: cesta de enterrada enche mais a barra que outras cestas.

**Valores do seu artifact** (agora são o padrão): ex.: Presença 30 s de recarga, King ult 5 pontos, Swap 40 s, Arranha-Céu 40 s, Luck ult 13 s, ultimate enche em 225 s.

---

## v0.26 — personagens com atributos, habilidades e ultimates

**Menus**
1. Menu principal → "Personagens (...)": abre a tela de escolha. Troque entre King / Luck / Bolt: a prévia 3D muda, as estrelas e as 4 habilidades com a tecla de cada uma aparecem. "Escolher" salva.
2. Jogar (local) → aparece a opção **Habilidades: Com / Sem**. "Escolher personagem e jogar" abre a escolha antes de começar.
3. Configurações → aba **Informações**: lista de controles com o que cada um faz + habilidades completas do personagem escolhido (na pausa: do personagem da partida). Aba Controles: dá para remapear Habilidade 1/2/3 e Ultimate.
4. Na partida **não** aparece mais o rodapé de controles. No rodapé: 4 ícones pequenos (1, 2, 3, 4 / ←↑→↓ no controle). Usou uma habilidade: o ícone escurece com o número de segundos e uma rodela vai enchendo. A ultimate tem um anel dourado que enche bem devagar e brilha quando está cheia.
5. Modo **Sem habilidades**: os ícones somem e as teclas 1–4 não fazem nada; os atributos (ex.: Bolt mais rápido) continuam.

**King** (comece a partida com ele)
6. (1) Olho do Rei: brilho vermelho na cabeça. Arremesse subindo a câmera além do normal → vai mais longe (até ~2×); a bola deixa rastro vermelho. Passe rápido para aliado bem longe também funciona.
7. (2) Presença: partículas vermelhas por 5 s. Um adversário a menos de 7 m que arremessar erra (bate no aro); se for você do outro lado (online), a borda da tela fica vermelha.
8. (3) Drible Perfeito com a bola: drible com aura vermelha na bola, não gasta carga; quem tentar roubar cai com estrelinhas ~4 s.
9. (4) Ultimate com a bola e a barra cheia (para testar rápido: ajuste "Ultimate: tempo para encher sozinha" para 30 no artifact): cutscene com barras de cinema e título. Skill check do drible (botão de arremesso): acertou → passa, corre, o defensor pula, o King gira em volta e arremessa (2º skill check, mais rápido). Acertou = **+7**. Errou qualquer um = rodada reinicia com a bola do adversário. Depois: todos voltam para onde estavam / round novo; o relógio não andou.

**Luck**
10. (1) No campo adversário com a bola: arremessa sozinho direto na cesta (às vezes erra). No próprio campo não faz nada.
11. (2) Abre um menu em cima: mouse para os lados (ou analógico / ←→) escolhe, arremesso/salto confirma, passe cancela. O escolhido ganha um trevo verde; se ele fizer cesta em 20 s, os pontos vão para o seu time.
12. (3) Impulso para onde a câmera olha; passando por quem tem a bola, rouba. Às vezes tropeça (atordoado 2 s).
13. (4) Ultimate: partículas verdes, mais rápido, cestas +1. Aperte 4 de novo para apostar: ganhou = efeito dourado, mais tempo e mais bônus; perdeu = modo acaba e fica atordoado 4 s.

**Bolt**
14. (1) Com a bola, olhando para um adversário perto: passa como raio, sai ~3 m na frente; o adversário fica atordoado.
15. (2) Segure 2 olhando para alguém: anel ciano no pé de quem vai trocar; solte = trocam de lugar com raios.
16. (3) Sem a bola: pulo altíssimo com trovão; adversários perto ficam atordoados; no ar bloqueia muito.
17. (4) Ultimate com a bola: menu de escolher adversário → cutscene do Duelo (closes nos rostos, raio entre os olhos). Skill checks seguidos e cada vez mais rápidos. Você errou = ele fica com a bola onde estava e o jogo continua; ele errou = Bolt enterra com trovão, **+7**.

**Online (2 PCs)**
18. No lobby: "Escolher personagem" muda o nome do personagem ao lado do seu nome para todos; o host escolhe Com/Sem habilidades.
19. Cutscene de qualquer jogador aparece para todos; no Duelo contra você, o skill check aparece na SUA tela e vale o que você viu.

**Bots**: usam as habilidades e as ultimates (mais no Difícil) e fazem os skill checks das cutscenes.

Testes automáticos novos: `--smoke-abilities` (14 verificações) e prints `--cut-shot <png> [--duel] [--miss]`.

---
## v0.25 — 3º personagem (Raio, nome provisório) e pele do Rei

**Atualizar:** menu principal → "Atualizar para v0.25".

1. **Menu principal:** clique em "Personagem" até aparecer **"Personagem: Raio"** (ordem: Rei → Ametista → Raio → Rei).
2. **Jogar (local) com o Raio:** cabelo ciano bem espetado, jaqueta preta de gola alta com **raios neon** (no peito, raio grande nas costas, zigue-zague nos lados), calça preta com zigue-zague neon do lado, tênis pretos com **sola ciano brilhando** e um raio na lateral. Olhos ciano.
3. **Animações:** ande, corra, quique, drible (X), passe, arremesse, pule, roube, enterre e fique pendurado no aro. Confira que os raios da jaqueta/calça acompanham o corpo e não "descolam".
4. **Expressões (Q / B):** com o Raio a roda mostra **Tranquilo, Focado, Sorriso confiante, Irritado, Empolgado, Surpreso**. Sofreu ponto = Irritado; comemorando = Empolgado.
5. **Rei:** a pele está mais rosada/bronzeada (menos branca), ainda clara. Mãos com a mesma cor do rosto.
6. **Bots:** alternam Rei / Ametista / Raio pela vaga.
7. **Online:** os dois precisam estar na v0.25 para verem o Raio (na v0.24 ele aparece como Rei).

---
## v0.24 — 2º personagem (Ametista, nome provisório) e troca no menu

**Atualizar:** menu principal → "Atualizar para v0.24".

1. **Menu principal:** botão novo **"Personagem: Rei"**. Clique: vira **"Personagem: Ametista"**; clique de novo volta ao Rei. Feche e abra o jogo: a escolha fica salva.
2. **Jogar (local) com Ametista:** você aparece com cabelo roxo em topete, casaco verde aberto com camiseta branca, calça cinza com barra dobrada e tênis branco/verde; pele morena e olhos âmbar. Mãos flutuando como no Rei.
3. **Outros jogadores:** bots/bonecos alternam Rei e Ametista pela vaga (provisório). Confira que o anel no chão continua mostrando o time.
4. **Animações:** com Ametista, ande, corra, quique, drible (X), passe, arremesse, pule, roube, enterre e fique pendurado no aro — tudo igual ao Rei (mesmo esqueleto).
5. **Expressões (Q / B):** com Ametista, a roda mostra **Relaxado, Focado, Sorriso convencido, Bravo, Rindo, Surpreso**. Com o Rei, os nomes de sempre. Atordoado = Surpreso; sofreu ponto = Bravo; comemorando = Rindo.
6. **Online:** cada um escolhe o personagem no menu ANTES de criar/entrar no lobby. No lobby aparece "Nome · Personagem". Na partida, cada um vê o personagem certo do outro. (Versão da rede mudou: host e cliente precisam estar na v0.24.)

---
## v0.23 — Roubo barrado pelo drible mais perceptível

**Atualizar:** menu principal → "Atualizar para v0.23".

1. Tente roubar (E / X sem bola) de alguém no **drible especial** (ou deixe um bot tentar em você driblando).
2. Na bola aparece um **clarão branco rápido**, um **anel azul** abrindo com um anel branco por dentro e uns **risquinhos** brancos; tudo some em ~0,35 s. Toca também um **"tsk"** curto e baixinho.
3. Tem que dar para notar que o roubo foi barrado, sem chamar muita atenção.
4. Roubo em quem NÃO está driblando: nada disso aparece.
5. Online: os dois veem/ouvem (o som não toca duas vezes).

---
## v0.22 — Rosto, quique, ondas da enterrada, roubo no drible, cara brava, som de cesta sofrida

**Atualizar:** menu principal → "Atualizar para v0.22".

1. **Rosto:** olhos maiores e mais altos na cabeça, sobrancelhas logo acima das pálpebras (nas 6 expressões da roda: Q / B). A cara não fica mais listrada de sombra do cabelo.
2. **Quique:** parado ou andando com a bola, a mão **fica no alto** e só encosta na bola nos últimos centímetros (amortece e dá um empurrãozinho). A bola desce e sobe sozinha no ar. Vale também no drible especial (mais baixo e rápido). Ajuste: artifact → "Personagem (visual)" → **Contato da mão no quique** (0,06 m).
3. **Enterrada certa:** brilho curto no aro, **onda fina** saindo do aro com um eco mais claro, onda leve no chão com poeira e faíscas em risquinhos laranja. Mais discreto que na v0.21. A câmera continua tremendo (ajustes iguais: "Efeito de impacto", "Tremor da câmera na enterrada").
4. **Roubo no drible:** tente roubar de quem está no drible especial (ou deixe um bot tentar em você driblando). Aparece um **anelzinho azulado com faíscas** na bola. Roubo em quem não está driblando não mostra isso.
5. **Cara brava:** quando o time adversário pontua, os jogadores do time que sofreu ficam **bravos sozinhos por 3 s**. Se você escolheu uma expressão na roda, a sua vale. Ajuste: **Cara brava ao sofrer ponto** (0 = desliga).
6. **Som:** quando o SEU time pontua, toca o sininho de sempre. Quando você **sofre** a cesta, toca a versão **descendo e mais grave**.
7. **Online:** cada um ouve o som do próprio time (o host ouve "sofrida" quando o cliente pontua e vice-versa). O efeito do roubo no drible e a cara brava aparecem para os dois.

---
## v0.21 — O Rei (1º personagem), animações novas, roda de expressões

**Atualizar:** menu principal → "Atualizar para v0.21".

**Personagem e mãos**
1. Comece um treino: todos os jogadores são o **Rei** (casaco preto com forro vermelho, coroa com brilho vermelho, olhos vermelhos). O time de cada um aparece no **anel colorido no chão** (azul/laranja) e na cor do nome.
2. As **mãos flutuam** (sem braços). Parado sem bola elas balançam de leve; andando/correndo elas vão e voltam no ritmo dos passos.
3. Tamanho: o Rei tem a altura da colisão (~1,8 m). Se quiser maior/menor: artifact → "Personagem (visual)" → **Tamanho do personagem**, salve o tuning.json, F5.

**Locomoção e quique**
4. Ande e corra (Shift): passos mais longos andando, corpo inclinado e passos rápidos correndo, quadril sobe e desce. Ajustes: **Passada andando / Passada correndo**.
5. Com a bola parado: a mão **encontra a bola no alto, empurra para baixo e volta a esperar** (sincronizado com o som do quique). Andando/correndo com a bola: o mesmo, com a outra mão na frente protegendo.
6. **Drible especial** (E no teclado / **X no controle**): bem agachado, tronco protegendo, a bola troca de mão de um lado para o outro e a outra mão fica na frente como escudo.

**Arremesso, passe, salto**
7. Segure o arremesso: agacha conforme carrega, bola acima da coroa com a mão direita embaixo e a esquerda do lado, olhando para cima. Solte: o corpo **estica na ponta dos pés** com um pulinho, a mão de arremesso segue para a frente e para cima.
8. Segure o passe: corpo arma para trás, as duas mãos dos lados da bola. Solte: as mãos **empurram para a frente** (passe alto: para cima).
9. Segure o pulo: agachamento fundo com as mãos para trás. No ar subindo: **mãos para cima** (toco) e um joelho dobrado; descendo, as pernas esticam; ao pousar: amassa e a poeirinha sobe do chão.
10. Arremesso no pulo: pernas no ar, parte de cima igual ao arremesso.

**Roubo, marcação, atordoado, comemoração**
11. Sem bola, perto de quem tem a bola adversária: **postura de marcação** (baixo, mãos abertas).
12. Roubo (E / X sem bola): **bote** com o corpo inclinado e uma mão esticada. Errou: fica **curvado, ofegante**, mãos baixas, cara brava.
13. Erre uma enterrada: atordoado, cambaleando, cabeça mole, mãos girando, cara de surpreso.
14. Seu time pontua: o Rei **comemora** pulando com as mãos alternando para cima (cara feliz). Fim da partida: quem ganhou comemora, quem perdeu fica cabisbaixo.

**Enterrada (impacto)**
15. Enterre (Espaço / A perto da cesta com a bola): sai do chão com um joelho alto, a bola **sobe e arma atrás da cabeça**, e no fim o corpo fecha e a bola **desce por cima do aro** (cara brava).
16. Acertando o skill check: **clarão**, **onda** saindo do aro e outra no chão, **faíscas**, **pancada grave** no som, aro tremendo e **câmera tremendo** (mais forte perto). O Rei **fica pendurado no aro** ~0,35 s balançando as pernas e depois cai (com poeira).
17. Ajustes (artifact, seção Enterrada): **Pendurado no aro**, **Tremor da câmera na enterrada**, **Efeito de impacto** (0 = desliga).

**Controles novos**
18. Controle: **X = drible (com a bola) e roubo (sem a bola)**. O **B** não faz mais drible.
19. Enterrada: só pelo **pulo** (A / Espaço) — o X com a bola agora é o drible.
20. **Roda de expressões**: segure **B** (controle) ou **Q** (teclado). Aparece uma roda com 6 carinhas (Sério, Focado, Sorriso frio, Bravo, Feliz, Surpreso). Aponte com o **analógico esquerdo** ou o **mouse** e **solte o botão**: o Rei fica com a expressão por **5 s** (ou até escolher outra). Soltar sem apontar não muda nada.
21. Com a roda aberta: o mouse não gira a câmera e, no controle, o analógico esquerdo não anda.
22. Sem expressão escolhida, o rosto muda sozinho: focado carregando o arremesso/driblando, bravo enterrando ou depois de errar o roubo, feliz comemorando, surpreso atordoado.
23. Configurações → Controles: aparece **"Expressões (segurar)"** para remapear. O rodapé mostra "Q expressões" / "B expressões".
24. Duração da expressão: artifact → "Personagem (visual)" → **Duração da expressão**.

**Online (com um amigo)**
25. Escolha uma expressão: o amigo vê no seu personagem (e você vê a dele). Enterrada certa: os dois veem o efeito, o tremor e o Rei pendurado no aro.
26. Os dois precisam estar na v0.21 (o protocolo mudou).

---
## v0.20 — Skill check mais simples

**Atualizar:** menu principal → "Atualizar para v0.20".

1. Faça uma enterrada: o anel agora é só uma faixa escura com um traço no ponto de partida, a **zona dourada** e uma **agulha vermelha**. **Não tem mais rastro** atrás da agulha, nem marquinhas, nem brilho em volta da zona.
2. Acerte: zona e agulha ficam verdes com ✓ por 0,75 s, agulha parada onde você apertou (sem o anel que se expandia).
3. Erre (cedo, tarde ou sem apertar): fica vermelho com ✗ por 0,75 s, agulha parada.
4. Lances livres: mesmo visual; na preparação a zona aparece sem agulha.

---
## v0.19 — Skill check mais bonito e resultado que fica na tela

**Atualizar:** menu principal → "Atualizar para v0.19".

1. Faça uma enterrada: o anel do skill check aparece com uma animaçãozinha de entrada (cresce rápido). Ele tem uma faixa escura, marquinhas, uma **zona dourada** (onde apertar) e uma **agulha branca com miolo vermelho** que deixa um rastro clarinho.
2. Quando a agulha chega perto da zona dourada, a zona brilha mais forte.
3. **Acerte** a enterrada: o anel continua na tela por **0,75 s**, com a agulha **parada onde você apertou**, zona/agulha/rastro **verdes**, um ✓ ao lado da zona e um anel verde que se expande e some. Depois o anel some suavemente.
4. **Erre apertando cedo**: a jogada erra na hora (como antes: bola cai, você fica atordoado), mas o anel continua 0,75 s, **vermelho**, com um ✗ e a agulha parada ANTES da zona — dá para ver quanto faltou.
5. **Erre apertando tarde** (passou da zona): mesmo resultado vermelho, agulha parada DEPOIS da zona.
6. **Não aperte nada**: quando acabar o tempo, aparece o resultado vermelho com a agulha logo depois da zona.
7. Lances livres (faça uma falta / sofra uma falta na enterrada): na preparação o anel já aparece com a zona marcada (sem agulha). Depois funciona igual aos itens 3 a 6. O resultado do 1º lance some quando o 2º começa.
8. Online (como cliente): o resultado aparece na hora em que você aperta (sem esperar o host), com a agulha onde você viu, e não aparece duas vezes.
9. No artifact, seção Enterrada: **"Resultado do skill check na tela"** (padrão 0,75 s) muda quanto tempo o resultado fica. Mude, salve o tuning.json, F5 e confira.

---
## v0.18 — Quadra nova (cena Court, linhas por shader, piso de madeira)

**Atualizar:** menu principal → "Atualizar para v0.18".

1. Comece uma partida (qualquer tamanho): o piso é de **tábuas de madeira** (clarinhas e algumas mais escuras), com uma **faixa azul-marinho** em volta das linhas até a mureta, e uma borda chanfrada escura descendo até a areia.
2. Linhas brancas: laterais, fundo, meio, círculo central, **garrafão retangular**, **semicírculo do lance livre** (metade de fora contínua, metade de dentro tracejada) e **linha de 3** (arco na frente, retas nos cantos).
3. No círculo central há um **anel azul com uma estrela**.
4. Troque entre quadra pequena, média e grande: as linhas laterais/de fundo e o piso acompanham o tamanho, mas **garrafão, círculos e o desenho do logo têm sempre o mesmo tamanho** (ficam ancorados no fundo e no centro). A madeira **não estica**: as tábuas têm o mesmo tamanho em todas as quadras.
5. Ande perto das linhas e longe delas: as linhas ficam nítidas, sem serrilhado forte nem "piscar" à distância.
6. Arremesse com os pés **logo atrás da linha de 3** (no arco e no canto): vale 3. Logo à frente: vale 2. A linha desenhada é exatamente a da regra.
7. Lance livre: o arremessador fica em cima da linha de lance livre do garrafão.
8. As cestas ficam um pouco mais perto da linha de fundo (1,575 m, medida FIBA; antes 1,8 m). No artifact, seção Quadra: **"Distância do aro à linha de fundo"** agora tem padrão 1,575.
9. As paredes invisíveis continuam na mureta branca, e a bola continua batendo no aro/tabela/poste normalmente.
10. Online: o amigo vê a mesma quadra.

---
## v0.17 — Cesta nova (modelo do Blender), rede que balança e aro que treme

**Atualizar:** menu principal → "Atualizar para v0.17".

1. Comece uma partida: as duas cestas são o modelo novo. A cesta que o AZUL defende tem poste/base/moldura azul-marinho e vidro azul-claro. A que o LARANJA defende tem tudo em vermelho/laranja e vidro pêssego.
2. Olhe a cesta de perto: aro vermelho com ganchinhos, rede branca em losango, tabela com moldura escura e acolchoado embaixo, quadrado branco, braço com diagonal, base acolchoada com faixa clara, estrela e rodinhas.
3. Arremesse e acerte (de preferência sem tocar no aro): a rede estica para baixo, abre e balança, e o aro dá uma tremidinha.
4. Arremesse e bata no aro: o aro treme (mais forte quanto mais forte a batida) e a rede balança um pouco para o lado.
5. Faça uma enterrada certa: o aro entorta para baixo, volta tremendo e a rede balança forte.
6. Enterrada errada: só a tremidinha de batida no aro, sem o tranco forte.
7. A física não mudou: a bola bate no aro, na tabela e no poste nos mesmos lugares de antes (o modelo segue as medidas do tuning).
8. No artifact, seção Quadra: **"Balanço da rede"** (padrão 1), **"Tremor do aro na enterrada"** (padrão 9 graus) e **"Tremor do aro na batida"** (padrão 1). 0 desliga. Aperte F5 e comece outra partida.
9. Mude "Raio do aro", "Altura do aro" ou o tamanho da tabela no tuning: o modelo acompanha (aro, rede, tabela, quadrado e braço se ajustam).
10. Online: o amigo também vê a rede balançar e o aro tremer, inclusive na enterrada.

---
## v0.16 — Bola na mão não gira

**Atualizar:** menu principal → "Atualizar para v0.16".

1. Parado, andando, correndo, driblando, virando no lugar ou trocando de mão: a bola na mão **não gira**, só sobe e desce.
2. Arremesse: a bola gira no voo.
3. Faça um passe: a bola gira no voo.
4. Deixe a bola solta rolar ou quicar no chão: ela gira conforme anda.
5. Ao pegar a bola, ela para de girar na hora, sem dar um tranco.
6. No artifact, "Giro da bola na mão" agora tem padrão 0. Se quiser um pouco de giro, suba o valor e aperte F5.

---
## v0.15 — Giro da bola no quique mais natural

**Atualizar:** menu principal → "Atualizar para v0.15".

1. Parado quicando a bola: ela quase não gira, só acompanha a mão (antes girava muito rápido).
2. Andando e correndo com a bola: ela gira devagar no sentido do movimento, sem "rodopiar".
3. Gire a câmera ou o boneco no lugar com a bola: ela não dá voltas rápidas.
4. Arremesse, passe e deixe a bola rolar solta no chão: aí ela continua girando normal (como rolando).
5. No artifact, seção Bola, ajuste **"Giro da bola na mão"** (padrão 0,15). 0 = não gira; 1 = como era antes. Aperte F5 no jogo para aplicar.
6. Online, o amigo também vê a bola girando devagar na mão.

---
## v0.14 — Bola nova (primeiro modelo do Blender)

**Atualizar:** menu principal → "Atualizar para v0.14" (ou baixe o .zip da release).

1. Comece uma partida: a bola tem o modelo novo, laranja (#E8742A) com as costuras escuras da concept. Vista de frente, mostra uma cruz e duas costuras curvas nas laterais, em ") | (".
2. A bola continua do mesmo tamanho e com contorno preto (visual toon), igual aos bonecos.
3. Role a bola no chão e arremesse: ela gira ao rolar e no voo. As costuras giram junto, sem "escorregar" pela superfície.
4. Olhe a bola de perto, em vários ângulos: as costuras não piscam e não somem, e não aparece fresta entre a costura e a bola.
5. Na sombra e no sol, as cores continuam legíveis (laranja e preto, sem ficar marrom demais).
6. Jogue online (host e amigo): os dois veem a bola nova.

---
## v0.13 — Seus valores do artifact viram padrão + passe rápido consertado

**Atualizar:** menu principal → "Atualizar para v0.13" (ou baixe o .zip da release).

**Valores do artifact**
1. Depois de atualizar, os valores que você tinha no `tuning.json` agora são os padrões do jogo (aro a 4,3 m, tabela menor, pulo e drible ajustados etc.). Os seus amigos recebem os mesmos valores.
2. Abra o artifact de tuning: os padrões dele batem com o que você salvou.

**Passe rápido**
3. Toque o passe com um aliado **andando/correndo** perto de você: a bola sai sempre e chega nele (antes falhava com o aliado em movimento).
4. Aperte o passe **um instante antes** de a bola chegar na sua mão (ou ainda no ar, logo antes de pousar): o passe sai assim que der, sem precisar apertar de novo. No artifact: "Memória do aperto do passe" (0,25 s).
5. Com um adversário bem no caminho, entre você e o aliado, o passe rápido continua não saindo (regra do corredor livre). Com o adversário ao lado do aliado, mas mais longe da bola que ele, agora sai.
6. Os bots continuam passando normalmente (eles usam a mesma checagem).

---
## v0.12 — Publicado no GitHub + botão Atualizar

**Primeira instalação (você e seus amigos)**
1. Baixe o `AbsoluteBasketball-windows.zip` em https://github.com/BladeGuyX/AbsoluteBasketball/releases/latest, extraia numa pasta (fora de "Arquivos de Programas") e abra o `AbsoluteBasketball.exe`.
2. No menu principal aparece o botão **"Atualizado (v0.12)"** (depois de "Procurando atualização..."). No canto: "v0.12 · Etapa 7".

**Quando sair uma versão nova**
3. Abra o jogo: o botão fica verde, **"Atualizar para vX"**. Clique: mostra "Baixando... %", o jogo fecha, abre uma janelinha azul "Atualizando...", e o jogo reabre já na versão nova.
4. Se der erro: o botão mostra o motivo; o log fica em `%TEMP%\AbsoluteBasketball-update.log`. Dá sempre para baixar o .zip à mão no link acima.
5. Seus valores de `tuning.json` ficam guardados em `tuning.old.json` (a versão nova começa com os valores padrão dela).

---
## v0.11 — Enterrada no X, pulo só ao soltar (início da Etapa 7)

1. Com controle: corra para a cesta com a bola até aparecerem as setinhas verdes e aperte **X** — sai a enterrada (o skill check continua no RT). O A também enterra.
2. No teclado: o E com a bola continua sendo drible (não enterra); a enterrada é o Espaço.
3. No rodapé, com controle, o X aparece como "roubo / enterrada".
4. Segure o pulo: o jogador fica agachado carregando até você soltar (não pula mais sozinho). Toque rápido: pula ao soltar.
5. O resto do jogo não mudou (a Etapa 7 até aqui é só preparação: scripts do Blender, esqueleto base e guia `docs/ARTE.md`).

---
## v0.10 — Arremesso no pulo, pulo mais rápido, rodapé menor, controle

**Antes:** apague o `Build\tuning.json` antigo (o tempo de carga do salto mudou).

**Arremesso no pulo**
1. Com a bola, segure o arremesso e aperte o pulo andando para qualquer lado: o jogador pula naquela direção, ainda mirando pela câmera.
2. Solte o arremesso no alto do pulo: a bola sai do ar (a prévia acompanha a altura).
3. Segure o arremesso o pulo inteiro: ao tocar o chão ele arremessa sozinho.
4. Sem estar carregando, o pulo com a bola continua sendo só a enterrada (perto da cesta, com as setinhas verdes).

**Pulo**
5. Toque rápido no pulo (sem bola): pula na hora em que você solta. Segurando: pula sozinho em ~0,18 s, sem ficar agachado esperando.
6. A trava ao pousar continua igual. No artifact: "Tempo de carga do salto".

**Rodapé**
7. As teclinhas do canto inferior esquerdo estão bem menores.

**Controle (Xbox por Bluetooth)**
8. Configurações → Controles, embaixo de "Corrida: alternar": aparece "Controles detectados: …" e se algum botão já chegou ao jogo.
9. Se aparecer o controle mas "nenhum botão chegou", é o Steam Input do Spacewar (AppID 480) capturando o controle. Desative: Steam → Biblioteca → Spacewar → botão direito → Propriedades → Controle → "Desativar Steam Input" (ou, com o jogo aberto, Shift+Tab → Configurações do controle). Feche e abra o jogo.
10. Teste rápido para confirmar: feche a Steam toda e abra o jogo — o controle deve funcionar offline.

---
## v0.9 (Etapa 6) — Ícones de botões, vibração, câmera

**Ícones**
1. Jogue com teclado/mouse: no rodapé aparecem teclinhas (Esq., Dir., R, Espaço, E, Shift, Esc) com o que cada uma faz.
2. Pegue o controle e mexa qualquer coisa: as teclinhas viram os botões do controle na hora (RT, RB, Y, A, X roubo, B drible, LT, Menu — A/B/X/Y coloridos). Volte ao mouse: voltam as teclas.
3. Remapeie um botão em Configurações → Controles: a dica do rodapé mostra o novo botão.

**Vibração (com controle)**
4. Pegar a bola, pousar e começar o drible: pulso leve. Seu time pontuar / acertar lance livre: médio. Roubarem de você, acertar enterrada, ficar atordoado: forte.
5. Configurações → Controles: "Vibração do controle" desliga tudo; "Força da vibração" ajusta. Usando teclado/mouse não vibra.
6. Funciona também como cliente online.

**Câmera**
7. Configurações → Controles: "Inverter eixo X", "Campo de visão" (−15° a +20°) e "Distância da câmera" mudam na hora.
8. Com o analógico direito, movimentos pequenos ficam mais precisos (curva); o giro máximo é o mesmo.
9. Carregando arremesso ou passe, a mira fica mais lenta/precisa (mouse e analógico).
10. No artifact: "Curva do analógico", "Mira carregando o arremesso" e a seção "Vibração (controle)".

---
## v0.9 — Correções (round, skill check, lance livre, drible, em cima de jogador, crash)

**Antes:** apague o `Build\tuning.json` antigo.

1. **Round:** gaste a estamina e as 2 cargas de drible, faça um roubo errado; quando a cesta sair e o round recomeçar, estamina cheia, 2 cargas e sem lentidão.
2. **Skill check da enterrada:** aperte bem cedo: o anel some **na hora**, a bola escapa da mão e você cai atordoado. Acertando: zona verde e cesta, como antes.
3. **Lance livre:** aperte cedo no 1º: o anel some, o jogador arremessa e a bola **bate no aro e erra**; quando ela toca o chão, o 2º lance começa. Erre o 2º também: a bola bate no aro e o jogo continua.
4. **Drible:** com um bot (Normal) colado em você, use o drible (E): na maioria das vezes ele dá o bote, erra e fica lento — passe por ele. No Difícil ele cai menos; no Fácil, mais. (Ajuste: "Chance de cair no drible" no artifact.)
5. **Em cima de jogador:** pule sobre um jogador parado: você escorrega para o lado e cai no chão, nunca fica em cima.
6. **Online:** o cliente que erra o skill check vê o anel sumir na hora também.
7. **Crash:** se o jogo fechar sozinho de novo, me mande o arquivo mais novo de `%APPDATA%\Godot\app_userdata\Absolute Basketball\logs\` (agora ficam até 40) e o horário aproximado.

---
## v0.8.2 — Skill check do cliente compensando o atraso da rede

**Os dois PCs precisam desta build nova** (versões diferentes não conectam).
1. Pela Steam, comecem uma partida. O amigo (cliente) enterra: acertando o ponteiro na zona branca **na tela dele**, a enterrada entra.
2. Faça o amigo sofrer uma falta (você pula na frente da enterrada dele): ele cobra os lances livres e consegue acertar normalmente.
3. Apertar cedo/tarde na tela dele continua errando. Para você (host) nada mudou.
4. Se o amigo errar sem apertar, o jogador dele fica uma fração de segundo a mais no aro antes de cair (é o host esperando o aperto chegar pela rede) — normal.

---
## v0.8.1 — Correção: pela Steam o amigo virava bot

**Os dois PCs precisam desta build nova** (versões diferentes não conectam mais — aparece aviso).
1. Pela Steam, crie o lobby e o amigo entra. Comecem a partida.
2. O amigo deve ver e controlar **o próprio jogador** (câmera atrás dele), e não assistir o host.
3. No host, o jogador do amigo deve se mexer conforme ele joga (não como bot).

---
## v0.8 — Etapa 5: multiplayer online (primeira versão)

**Antes:** a pasta `Build` agora tem `steam_api64.dll` e `steam_appid.txt` (480) ao lado do .exe — não apague. Para a Steam, deixe a Steam aberta.

**Abertura do jogo**
1. Com a Steam aberta, abra o `AbsoluteBasketball.exe`: a janela pode piscar uma vez (o jogo se reabre para o overlay da Steam entrar). Na Steam você aparece "jogando Spacewar" (é o app de teste).
2. Shift+Tab deve abrir o overlay da Steam (se não abrir, o convite pela lista do jogo continua funcionando).

**Teste sozinho, duas janelas no mesmo PC (IP direto)**
3. Abra o jogo **duas vezes**. Na janela 1: Online → "Hospedar por IP". Aparece o lobby com você no AZUL e vagas de bot.
4. Na janela 2: Online → troque o nome → "Entrar por IP" (127.0.0.1). Ela entra no lobby (aparece nas duas janelas, no time com menos gente).
5. Troque de time nas duas janelas ("Entrar neste time"); mude as configurações no host (quadra, pontos, jogadores por time): o cliente vê mudar e não consegue mexer.
6. Host → "Começar partida": as duas janelas entram na partida com contagem; vagas vazias são bots.
7. Jogue um pouco em cada janela: mover, arremessar, passar, pular, roubar, driblar, enterrar. Tudo que um faz aparece no outro; placar, sons e mensagens iguais.
8. Faça uma falta enterrando por cima de alguém: os lances livres aparecem nas duas janelas (o skill check só para quem cobra).
9. Esc no cliente: abre o menu mas **o jogo não pausa**. "Sair da partida online" no cliente: no host aparece que um bot assumiu.
10. Fim de jogo: no host "Jogar de novo" (recomeça para os dois) ou "Voltar ao lobby" (os dois voltam ao lobby). No cliente aparece "Aguardando o host...".
11. Feche a janela do host no meio da partida: o cliente volta ao menu com o aviso de que a conexão caiu.

**Com um amigo pela Steam (dois PCs, duas contas)**
12. Os dois com a Steam aberta e o jogo aberto. Você: Online → "Criar lobby (só amigos)". No lobby aparece o **código** e, à direita, a lista de amigos online com "Convidar".
13. Convide o amigo (pela lista ou "Abrir convite da Steam"). Ele aceita pelo chat da Steam **com o jogo já aberto** e entra no lobby. Se o convite não chegar: ele digita o código em Online → "Entrar com código".
14. Comecem a partida e joguem uns minutos. Me diga o ping que aparece no lobby do cliente e se sentiu atraso no próprio boneco (ainda não tem predição — o boneco do cliente responde com o atraso da rede).
15. "Criar lobby (público)" e, no outro PC, "Procurar lobbies públicos": o lobby aparece na lista.

---
## v0.7 — Lances livres, enterrada sem corrida, bloqueio dos bots

**Antes:** apague o `Build\tuning.json` antigo (vários valores padrão mudaram).

**Enterrada**
1. Com a bola, **andando** (sem Shift) em direção à cesta adversária, a até ~7 m: aparecem **duas setinhas verdes** piscando acima da mira. Longe, de costas ou de lado para a cesta, elas somem.
2. Com as setinhas, aperte Espaço: enterra (não precisa correr). Parado e virado para a cesta também vale.
3. No skill check, aperte **Espaço** na hora certa: **não vale** (erra e fica atordoado). Só o botão esquerdo vale.
4. A zona branca ficou um pouquinho maior (0,06 s).

**Ritmo**
5. Segure o arremesso: sai sozinho em **3 s**. Segure o passe: sai sozinho em **3 s**.
6. Com a bola você fica um pouco mais lento que antes. Driblando (E), a velocidade é 70% de andar (e não dá para correr driblando).

**Falta → lances livres** (enterre por cima de um adversário que pula)
7. Apito, pausa curta, e você vai para a **linha de lance livre**; todos os outros ficam parados nos lados do garrafão.
8. Aparece o **anel do skill check** (depois de ~1 s). Aperte o botão esquerdo quando o ponteiro chegar na zona branca: a bola sai sozinha e **entra** (+1).
9. Erre o 1º de propósito (cedo ou sem apertar): zona vermelha e vai **direto para o 2º**.
10. Erre o 2º: a bola bate no aro e **todos voltam a se mexer** (rebote valendo).
11. Acertando o 2º: o round recomeça com o outro time.
12. Quando um bot sofre falta, ele cobra (às vezes erra).

**Bots**
13. Arremesse com um bot perto de você: ele se coloca **na frente da bola** e pula quando você solta — e quando pula, normalmente bloqueia. Sem bot perto (ou longe da trajetória), ele não pula à toa.
14. Seus aliados bots sem a bola trocam de lugar procurando espaço, às vezes cortam para a cesta e ficam se mexendo em vez de parados. Defensores sem marcar ficam em zona acompanhando a bola.
15. Com bonecos de treino: os bonecos passeiam devagar perto do lugar deles; o adversário volta para a posição quando você chega perto da cesta dele.

---
## v0.6 — Enterrada revisada + Etapa 4 (bots)

**Antes:** apague o `Build\tuning.json` antigo.

**Enterrada**
1. Com a bola, corra (Shift) para a cesta adversária: dá para enterrar bem mais de longe (até ~7 m).
2. O skill check está bem mais difícil: zona branca bem fina e o ponteiro muda de velocidade a cada enterrada.
3. Acerte o skill check com **Espaço** (em vez do botão esquerdo): também vale.
4. O tapinha não existe mais (pular perto da bola no aro é só um salto normal).

**Bots (menu → Outros jogadores: Bots; escolha a dificuldade)**
5. Partida 2x2 (1 aliado, 2 adversários), Normal. Os adversários atacam: infiltram, enterram (às vezes erram o skill check e ficam atordoados), passam e arremessam (acertam mais ou menos metade).
6. Na defesa deles: um bot marca você entre você e a cesta, tenta roubar quando você não está driblando/carregando, e pula contra seus arremessos e enterradas (enterrada bloqueada = falta a seu favor).
7. Seu aliado bot se posiciona livre em volta da cesta; às vezes passa para você.
8. Bola solta: o mais perto de cada time vai buscar.
9. Compare **Fácil** (erra bastante, reage devagar) e **Difícil** (acerta mais, reage rápido).
10. Escolha "Bonecos de treino": volta o comportamento antigo (bonecos parados) para treinar.
11. Partidas maiores (ex.: quadra Grande, 4x5) devem continuar fluindo, sem bots travados num canto.

---
## v0.5 — Indicativos, prévia, cursor + Etapa 3 (enterrada e tapinha)

**Antes:** apague o `Build\tuning.json` antigo. Jogue em **tela cheia** (onde aconteciam os problemas do cursor).

**Cursor (tela cheia)**
1. No menu principal o cursor aparece normalmente. Dê alt-tab, volte e mexa o mouse: o cursor acompanha na hora.
2. Comece a partida: sem cursor. Dê alt-tab e volte (abre a pausa, com cursor). Continue: **sem cursor**. Repita 3 vezes.

**Indicativos (sem texto)**
3. Segure o passe: aparece uma **seta reta amarela** abaixo da mira e um anel enchendo (passe automático em 4 s). Aperte **R/Y**: vira um **arco rosa** (passe alto).
4. Segure o arremesso: anel laranja em volta da mira enchendo até o arremesso automático.
5. Drible (E com a bola): anel laranja curto esvaziando. Erre um roubo: anel vermelho. Ao pousar de um salto: anel cinza rápido.

**Prévia e passe**
6. Faça uns 10 arremessos de vários lugares (parado e andando): a bola deve seguir **exatamente** os pontos amarelos.
7. Passe carregado: a bola vai um pouco menos longe/forte que antes.

**Enterrada (Etapa 3)**
8. Com a bola, **corra (Shift)** direto para a cesta adversária e aperte **Espaço** a menos de ~3 m: o jogador voa até o aro e aparece o **skill check** (anel com zona branca à esquerda e ponteiro vermelho).
9. Aperte o **botão esquerdo** quando o ponteiro estiver na zona branca (= quando a bola toca a cesta): a zona fica verde e é cesta (+2).
10. Erre de propósito (aperte cedo ou não aperte): zona vermelha, a bola cai do lado do aro, o jogador cai e fica **atordoado 2 s** (estrelinhas, anel cinza, não anda nem age).
11. Andando (sem correr) ou de longe/de lado, Espaço com a bola não faz nada.

**Falta**
12. Ande devagar com a bola até perto da cesta adversária: o boneco adversário vai para a frente da cesta. Corra e enterre por cima dele: ele pula, **apito**, e o round recomeça com **você com a bola** (sem contagem).
   (Se você chegar rápido, ele não dá tempo de chegar — enterrada livre.)

**Tapinha**
13. Arremesse na cesta adversária e corra para baixo dela. Quando a bola estiver quicando no aro/bem perto dele, pule **na direção da cesta**: o jogador voa até a bola e completa a cesta sozinho (sem skill check).
14. Se um adversário pular e bloquear um tapinha, **não** é falta.

---
## v0.4 — Revisão da Etapa 2 (arremesso, passe carregado, HUD limpa, mouse, drible)

**Antes:** apague o `Build\tuning.json` antigo (o jogo recria com os valores novos).

**Arremesso**
1. Segure o arremesso sem mexer a câmera: a distância **não muda** com o tempo. Suba/desça a câmera: a trajetória amarela vai mais longe/mais perto, até o máximo logo de cara. A barra laranja mostra a "força" (= distância usada), **sem texto**.
2. Segure por 4 s: arremessa sozinho.
3. Colado na cesta adversária: **não existe mais bandeja automática** — você precisa mirar com a câmera.
4. Fique embaixo da cesta e jogue a bola para cima passando por dentro do aro (ou faça um passe carregado de baixo): ao descer de volta pelo aro **não conta ponto**.
5. Arremesse na tabela (quadrado): ajuda um pouco, mas não entra sempre.

**Passe**
6. Toque rápido no **botão direito / RB**: passa para o aliado livre mais próximo (alcance um pouco maior); a bola vai mais rápida e mais reta.
7. Segure o passe: o jogador anda **bem devagar (25%)** e não aparece marcador em ninguém. Solte: a bola é lançada **na direção da mira/câmera** (mesmo sem aliado ali). Com **R / Y** durante a carga, lança em arco alto.
8. Segure o passe por 4 s: lança sozinho na direção da câmera.
9. Tente acertar a cesta adversária com um passe carregado: é possível, mas difícil (sem ajuda).
10. (A imunidade a roubo enquanto carrega o passe só dá para sentir quando os bots roubarem, na Etapa 4; os bonecos não roubam.)

**Outros**
11. **Estamina:** a barra verde demora mais para acabar correndo e recarrega um pouco mais devagar.
12. **Drible: tecla E** (com a bola). O boneco agacha, inclina para frente e quica a bola bem mais rápido, trocando de mão. Sem a bola, **E** continua sendo roubo.
13. Segure o **salto** e gire a câmera: o boneco vira para onde a câmera olha (dá para pular de lado andando para o lado).
14. **Sem avisos no meio do jogo:** roubar, tocar, interceptar ou passar sem aliado não mostra texto. Só aparecem o "+2/+3", prorrogação e fim de partida.
15. **Mouse:** durante a partida o cursor **não aparece**. Esc → aparece no menu de pausa; Continuar → some de novo.
16. Dê **alt-tab** com o jogo no menu principal e na pausa, volte e mexa o mouse: o cursor deve acompanhar na hora (sem ficar parado).

---
## v0.3 — Ajustes da v0.2 + Etapa 2 (passe, salto, roubo, drible)

**Antes:** apague o `Build\tuning.json` antigo (o jogo recria com os valores novos).

**Ajustes de arremesso**
1. Partida com 1 boneco aliado e 1 adversário (padrão do menu). A contagem 3-2-1 aparece **só no início**; depois de cesta, o round recomeça direto.
2. Segure o arremesso com a câmera no meio da tela: a barra mostra "3.0 m (máx. ...)". **A distância não cresce sozinha** — só o máximo cresce (≈1,6 s até 14 m). Suba a câmera para usar mais distância; se pedir mais que o máximo aparece "carregue mais". Desça a câmera para encurtar.
3. Mire **quase** certo na cesta adversária: a trajetória corrige um pouquinho. Mire bem errado: nenhuma correção (sem "teletransporte").
4. Arremesse um pouco longo de propósito, acertando o **quadrado laranja da tabela**: a bola deve cair na cesta na maioria das vezes.
5. Faça uns 10 arremessos de meia distância: a maioria entra; às vezes bate no aro e sai.
6. Compare os três tamanhos de quadra (a Grande é enorme) e sinta a corrida um pouco mais rápida.

**Passe**
7. Toque rápido no **botão direito / RB**: passa para o aliado livre mais próximo. O aliado devolve depois de ~1 s.
8. Segure o passe e gire a câmera: um **marcador amarelo** aparece em cima do aliado na direção da câmera. Solte para passar.
9. Segurando o passe, aperte **R / Y**: o marcador fica **rosa** = passe alto (arco por cima). Aperte de novo para voltar ao normal.
10. Fique com o boneco adversário entre você e o aliado: o passe normal não acha alvo ("Nenhum aliado livre"); o passe alto funciona.

**Salto e bloqueio**
11. Sem a bola, toque **Espaço / A**: salto rápido. Segure: agacha parado e pula mais alto ao soltar. Ao pousar, fica ~0,5 s travado ("POUSANDO").
12. Andando/correndo e pulando: o salto vai na direção em que você se movia; no ar não dá para mudar.
13. Com a bola, chegue colado no boneco adversário e arremesse: ele pula; se a bola passar nos braços dele, **TOCO** (a bola quica e cai, ele não pega).

**Roubo e drible**
14. Faça uma cesta para a posse ir ao adversário (ou espere ele pegar a bola). Ele anda até a cesta dele com a bola.
15. Chegue perto e aperte **E / X**: bote para frente. Se ele estiver driblando, falha: "LENTO" por 2 s (sem correr, pular ou roubar). Tente de novo quando ele não estiver driblando: **ROUBOU!**
16. Com a bola, aperte **Q / B**: drible de 1 s (troca de mão, mais lento, "DRIBLANDO (imune)"). As 2 bolinhas de DRIBLE na HUD gastam e recarregam (1 a cada 10 s, preenchendo aos poucos).
17. Durante o drible você não consegue arremessar nem passar.

---
## v0.2 — Etapa 1 revisada (escala, arremesso novo, animações, sons, tela cheia)

**Antes:** apague o `Build\tuning.json` antigo, se tiver (o jogo recria com os valores novos).

**Tela cheia / alt-tab**
1. Abra o jogo. Em Configurações → Geral, desligue **Tela cheia**: deve virar janela (80% da tela, centralizada). Ligue de novo: volta para tela cheia.
2. Feche e reabra: o jogo deve abrir no modo que você deixou.
3. Durante a partida, dê **alt-tab** e volte: a partida fica **pausada** e a câmera não dá "pulo". Clique em Continuar.

**Escala**
4. Inicie uma partida em cada tamanho: a **Pequena** deve ser claramente maior que a antiga Grande; a bola bem maior; a cesta maior e mais alta.

**Animações e quique**
5. Parado com a bola: o jogador **continua quicando**, com a mão direita acompanhando a bola. Som do quique baixinho.
6. Andando e correndo: pernas alternando, corpo balançando e inclinando para frente; braço esquerdo protegendo.
7. Carregando o arremesso: agacha com a bola acima da cabeça. Ao soltar: pulinho com os braços esticados para cima.

**Arremesso**
8. Segure o arremesso com a câmera reta (meio da tela ou acima): a barra mostra **ALCANCE x m** subindo devagar (≈2 s até 13 m). A trajetória amarela acompanha.
9. Ainda segurando, abaixe a câmera: o alcance diminui. Suba de novo: volta ao alcance carregado.
10. Segure sem soltar: com **3 s** o jogador arremessa sozinho. R / Y **não** cancela mais.
11. Mire um pouco ao lado da cesta adversária: a bola é puxada para ela. Faça o mesmo na **sua** cesta: sem ajuda (e a cesta dá ponto para o LARANJA).
12. Do meio da quadra Pequena não deve alcançar a outra cesta (fim da quadra).
13. Chegue a menos de 3 m da cesta adversária: a barra mostra **BANDEJA**; um toque no botão faz um arremesso alto e certeiro.

**Sons**
14. Faça uma cesta: "fsss" da rede + sininhos. Vença a partida: fanfarra. Modo por tempo até zerar: buzina (mais suave que antes).

**Tuning**
15. No painel de ajustes (seção Arremesso), mude "Alcance com carga máxima" para 20, cole no `Build\tuning.json`, aperte F5 no jogo: o alcance passa a ir até 20 m.

---
## v0.1 — Etapa 1 (núcleo jogável)

**Menu e configurações**
1. Abra o `.exe`. Deve abrir em **tela cheia** com o menu (céu azul, título, botões).
2. Configurações → Geral: mexa no volume geral (efeito audível na partida) e desligue/ligue **Tela cheia** (alterna na hora).
3. Configurações → Controles: troque "Arremesso" (teclado) para outra tecla; troque "Salto" (controle) para outro botão. Feche e reabra o jogo: os atalhos devem continuar trocados. "Restaurar controles padrão" volta tudo.
4. Ative **Corrida: alternar** e confirme na partida que um toque no Shift liga a corrida e ela desliga ao parar de andar.

**Partida**
5. Jogar (local) → escolha quadra **Pequena**, modo **Por pontos**, 5 pontos → Iniciar.
6. Contagem **3, 2, 1, VAI!** com bipes; antes do "VAI!" você não anda.
7. Ande (WASD / analógico esquerdo): a bola **quica sozinha** ao andar e fica na mão parado. Gire a câmera (mouse / analógico direito).
8. Segure **Shift / LT**: corre mais rápido, barra verde (estamina) desce; ao soltar, recarrega rápido. Com estamina zerada não corre.
9. Segure **botão esquerdo / RT**: braços sobem, barra **FORÇA** enche, aparecem **pontos amarelos** da trajetória. Solte → arremessa.
10. Segure e aperte **R / Y** → "Arremesso cancelado", você continua com a bola. Segure por 4 s → cancela sozinho.
11. Acerte uma cesta de dentro do garrafão → **+2**; de trás do arco grande → **+3**. Depois de cada cesta: pausa curta, você volta ao meio e a contagem recomeça.
12. Erre de propósito: a bola quica no aro/tabela/chão; ande até ela para pegar. Uma bola **subindo** não pode ser pega; **caindo** pode.
13. Chegue a 5 pontos → tela de **vitória** com "Jogar de novo" e "Menu principal".
14. Teste o modo **Por tempo** (1 min): o relógio desce só durante o jogo; ao zerar empatado (0x0) aparece "PRORROGAÇÃO".
15. Esc / Menu (controle) pausa; "Configurações" funciona dentro da pausa.
16. Troque entre teclado e controle no meio da partida sem configurar nada.

**Tuning**
17. Abra o artifact de tuning, mude "Velocidade andando" para 8, copie, cole em `Build\tuning.json`, salve, volte ao jogo e aperte **F5**: aparece a mensagem no canto e você fica bem mais rápido.

**O que reportar:** sensação do arremesso (força/ângulo/assistência), velocidade, câmera, qualquer travamento ou erro.
