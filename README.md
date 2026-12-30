# FALHA • Terminal 07

FPS para Windows. Ataque e defesa em partidas 4 × 4, treino e salas LAN sem bots.

[Baixar para Windows](https://github.com/EDUARDO-SEBBEN/Falha/releases/latest/download/Falha_Windows.zip) · [Projeto com Blender](https://github.com/EDUARDO-SEBBEN/Falha/releases/latest/download/Falha_Completo.zip) · [Histórico](https://github.com/EDUARDO-SEBBEN/Falha/releases)

## Versão 0.19.0 - Desempenho em LAN e câmera pós-morte

Após a queda, a câmera segue um aliado vivo em primeira pessoa. Use o scroll, os botões esquerdo e direito do mouse ou as setas para pular a animação ou trocar de aliado. Se o jogador observado morrer ou sair, a câmera procura outro aliado. Sem aliados vivos, aguarde a rodada seguinte.

O jogo reaproveita memória na rede, atualiza apenas a parte necessária da interface durante o deslocamento e processa várias smokes e perfurações na GPU quando compatível. A alternativa por CPU continua disponível automaticamente. A resolução, a qualidade selecionada e as regras da partida foram mantidas. Use a mesma versão em todos os computadores.

## Versão 0.18.0 — Passos silenciosos e C4

Correção do encerramento ao terminar os 15 segundos de compras. O banco do mixer agora contém todas as 54 variações de passos. O som da explosão da C4 tem identificador próprio, separado dos passos no cascalho.

- Segure Q para caminhar devagar sem emitir passos, inclusive na LAN. A caminhada silenciosa tem prioridade sobre a corrida. Saltar, aterrissar, atirar e recarregar continuam audíveis.
- Há uma única C4 por rodada. Em LAN o portador inicial alterna entre atacantes conectados. Contra bots, o jogador humano começa com a C4 quando joga de TR.
- Feche a loja com B ou Esc. Com a C4 no inventário, pressione 4 para soltar sem trocar de arma. Aproxime-se e use X para pegar. A C4 tem prioridade sobre armas no chão. Z continua soltando armas. Na loja, 4 continua selecionando a categoria Precisão.
- Apenas o portador pode plantar segurando E no A ou B. Morte ou saída do portador deixa a C4 no chão enquanto a sala continua ativa. Os CTs não podem coletá-la. Os bots atacantes podem recuperá-la.
- O radar do ataque indica a C4 em amarelo. Os controles podem ser alterados em Configurações → Controles. Se 4 já estava em uso, confira a tecla atribuída a Soltar C4.
- Todos os participantes da LAN e do Radmin precisam atualizar para a mesma versão. O novo protocolo sincroniza o portador, a posição do item e os códigos de áudio.

## Versão 0.17.0 — Arsenal & Imersão

### Compra
- O Arsenal flutua sobre a partida durante os 15 segundos da base. Use B (ou a tecla remapeada) para abrir e fechar, Esc para fechar e Tab para o placar. A contagem muda de cor nos cinco segundos finais.
- Selecione a categoria com 1 a 6. Clique no item, use F1 a F3 conforme o cartão ou Enter sobre a seleção. Fora da loja, as teclas de função continuam disponíveis para as opções de jogo.
- Clique direito vende itens elegíveis comprados na rodada. A previsão de saldo mostra o custo líquido após trocas. R repete as compras válidas da última rodada, priorizando arma principal, pistola, proteção, kit e granadas. Itens já possuídos, exclusivos do outro time ou acima do saldo são ignorados. Na LAN, o anfitrião valida cada pedido. A troca de lado mantém a restrição do kit.
- Os atributos usam os parâmetros do jogo. Alcance é a distância até restarem 80% do dano inicial. Cadência nominal usa o intervalo entre tiros, antes das pausas de rajada, do ferrolho e da recarga. Velocidade é o multiplicador da arma sobre a velocidade básica. A munição é a de uma compra nova.
- O Blender gera 14 ilustrações originais transparentes. As armas vêm dos modelos do jogo. Os coletes, capacete e kit são ilustrações 3D próprias para o inventário. A faca já vem equipada, o capacete acompanha o colete II. Não há categoria de pesadas. Para recriar o pacote local, use Blender 5.3 na raiz com blender -b --python-exit-code 1 -P Fonte/arsenal.py. O carregamento de dados/arsenal.bin ocorre na inicialização.

### Áudio
- Nove perfis de piso com seis variações sintetizadas por perfil, alternância de pés, ruído de tecido, cadência por deslocamento, impulso e aterrissagem. O Terminal combina altura da passarela, vegetação e poças com zonas acústicas para outros pisos. As zonas são aproximações da superfície visual.
- O áudio usa estéreo com atenuação, panorâmica e filtro por direção, altura e obstruções. Não há simulação binaural por HRTF. Há 32 vozes reutilizáveis, com prioridade para a C4. O áudio já enviado ao dispositivo tem a latência dos buffers do Windows.
- E inicia o desarme. Solte para cancelar e manter o clique inicial audível. O anfitrião distribui o clique, a manipulação, a interrupção e a confirmação. O kit leva 4 segundos, sem kit são 8 segundos e a C4 continua com 45 segundos.
- Em Configurações → Áudio ajuste o nível geral e sete grupos, escolha a saída do Windows e teste a posição com fones. O jogo não tem trilha musical de menu.

### Vídeo e desempenho
- A primeira execução usa tela cheia sem bordas nativa. Alt + Enter ou F11 alterna entre janela e sem bordas. F12 alterna tamanhos em janela. Confirme com Enter ou reverta com Esc em até 15 segundos.
- Configurações → Vídeo permite escolher monitor, janela, sem bordas e modo exclusivo conforme suporte do Windows. A frequência é selecionável em modo exclusivo. A janela respeita a área útil. V-Sync depende do driver OpenGL. A escala de 50 a 100% afeta a cena, mantendo a resolução do HUD. O fundo do Arsenal não usa desfoque.
- O jogo reutiliza a base do radar e a textura do HUD quando os dados visíveis permanecem iguais. A fumaça simples também usa a GPU na qualidade baixa se houver suporte. Os outros casos mantêm o cálculo anterior.
- A partida local funciona sem internet. O atualizador consulta o GitHub quando há conexão. Todos os participantes da LAN devem atualizar para a mesma versão devido ao protocolo de áudio e compra.
- Testes adicionais com Jogo.exe --test17. Consulte TESTES.txt. Capturas disponíveis em Imagens/arsenal17.png, Imagens/video17.png e Imagens/audio17.png.

## Atualização anterior • 0.16.0
Terminal 07 recebeu chanfros, normais suavizadas, objetos com níveis de detalhe, marcas e vegetação junto às paredes. A luz solar pré-calculada complementa o mapa de luz indireta. O modo Alto usa mapas de normal e rugosidade no reboco próximo, oclusão em espaço de tela e brilho leve com GLSL. O modo Baixo evita esses passes. Curva de cor inspirada em ACES no caminho GLSL. Para reconstruir os novos dados com Blender 5.3, execute blender -b --python-exit-code 1 -P Fonte/terminal16.py na raiz antes de compilar. O script utiliza Terminal.blend e os materiais do próprio projeto.

## Multiplayer
Após a queda em terceira pessoa na LAN, acompanhe aliados vivos em primeira pessoa. Use o scroll, os botões esquerdo e direito ou as teclas de virar para mudar de aliado. Se ele sair ou morrer, a câmera passa ao próximo. Sem aliados, aguarde a próxima rodada. As duas equipes precisam usar a mesma versão.
O jogo reaproveita geometria estática e buffers de imagem. Qualidade, resolução e regras da partida foram mantidas.

LAN e Radmin com 15 s de compra, 70 s de ação e 45 s de C4. Após a 12ª rodada, as equipes invertem os lados e mantêm pontos, dinheiro e equipamento dos sobreviventes, exceto kits. Vence quem atingir 17 ou liderar ao fim de 24 rodadas. Empate em 12 a 12. A sala permanece aberta para revanche.
Em Configurações > Controles, clique e pressione a tecla desejada. E abre ou fecha portas. Segure E para a C4. Z solta a arma, X coleta a mais próxima e troca a arma do mesmo tipo. Durante a compra, feche a loja com B para soltar armas. Clique direito no item marcado VENDER para receber seu preço de tabela, até o limite de 10.000 CR. Itens coletados ou trazidos da rodada anterior não têm devolução direta.

## Jogar
Extraia o pacote para uma pasta gravável, mantenha os arquivos juntos e abra **Falha.exe** na raiz. Crie um atalho para esse arquivo. A v0.12 requer esta migração manual uma vez. Em LAN todos devem usar a mesma versão. Consulte JOGAR_LAN.txt.

## Jogar a distância com Radmin VPN
Os dois jogadores precisam da v0.19.0 ou superior, na mesma versão. Entrem na mesma rede privada do Radmin VPN e abram Jogar em LAN. O anfitrião deve conferir se Radmin VPN e o IPv4 26.x.x.x aparecem no seletor. Clique no endereço para trocar de rede. Crie a sala, copie o convite e envie somente aos amigos. O convidado escolhe o lado oposto, cola o convite com Ctrl + V e clica em Entrar na sala. O anfitrião inicia quando todos estiverem presentes.
Se o adaptador não aparecer, conecte a VPN e reabra o menu de LAN. A sala usa TCP 28761 no endereço escolhido. O processo que hospeda é Jogo.exe da pasta ativa A ou B. Não exponha essa porta no roteador.

## Atualizações
Ao abrir o menu e a cada 30 minutos no menu inicial, o jogo consulta o canal estável. Também é possível clicar em Verificar. Atualizar agora baixa o pacote do jogo, confere tamanho e SHA-256, testa a inicialização, ativa a nova pasta e reinicia o jogo. Mais tarde mantém o aviso no rodapé. Sem internet o modo local continua disponível. O jogo não pede login. O código e as peças editáveis ficam fora do pacote de atualização.

Se uma versão falhar logo ao abrir, o iniciador tenta a outra pasta. Para voltar manualmente, feche o jogo e troque A por B ou B por A em canal.txt se ambas existirem. O perfil fica em LocalAppData/Mezzold/Falha. O iniciador da raiz permanece estável. Mudanças incompatíveis no próprio iniciador exigiriam uma migração manual. O hash verifica integridade e a distribuição depende do controle da conta GitHub. Os executáveis não têm assinatura Authenticode.

## Desenvolvimento
No Windows com .NET Framework 4.8 e Python 3, execute compilar.ps1 com PowerShell na raiz do projeto. Os pacotes ficam em dist. Para testar, execute Jogo.exe com --test e depois --test-update dist. Os testes gráficos precisam de OpenGL. A pasta Fonte inclui os geradores Blender. O jogo usa os arquivos otimizados de dados.

## Publicar
Prepare uma versão numérica crescente no formato 0.18.0. Atualize VERSAO, VersionName em Fonte/Atualizacao.cs e os rótulos de versão em Falha.cs, Interface.cs, Sala.cs e TesteLan.cs. Se a comunicação LAN mudar, ajuste Protocol em Rede.cs. Mantenha a versão de simulação de TesteUpdate.cs superior à atual. Compile, teste e envie a alteração de VERSAO com o código para main. O fluxo publicar.yml compila e publica o jogo, o projeto, a atualização e o manifesto. Commits comuns não notificam os jogadores. Não edite anexos de versões publicadas. Corrija em versão superior.

