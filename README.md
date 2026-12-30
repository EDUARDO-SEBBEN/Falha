# FALHA • Terminal 07

FPS para Windows. Ataque e defesa em partidas 4 × 4, treino e salas LAN sem bots.

[Baixar para Windows](https://github.com/EDUARDO-SEBBEN/Falha/releases/latest/download/Falha_Windows.zip) · [Projeto com Blender](https://github.com/EDUARDO-SEBBEN/Falha/releases/latest/download/Falha_Completo.zip) · [Histórico](https://github.com/EDUARDO-SEBBEN/Falha/releases)

## Versão 0.16.0
Terminal 07 recebeu chanfros, normais suavizadas, objetos com níveis de detalhe, marcas e vegetação junto às paredes. A luz solar pré-calculada complementa o mapa de luz indireta. O modo Alto usa mapas de normal e rugosidade no reboco próximo, oclusão em espaço de tela e brilho leve com GLSL. O modo Baixo evita esses passes. Curva de cor inspirada em ACES no caminho GLSL. Para reconstruir os novos dados com Blender 5.3, execute blender -b --python-exit-code 1 -P Fonte/terminal16.py na raiz antes de compilar. O script utiliza Terminal.blend e os materiais do próprio projeto.

## Multiplayer
Após a queda em terceira pessoa na LAN, acompanhe aliados vivos em primeira pessoa. Use o scroll, os botões esquerdo e direito ou as teclas de virar para mudar de aliado. Se ele sair ou morrer, a câmera passa ao próximo. Sem aliados, aguarde a próxima rodada. As duas equipes precisam usar a mesma versão.
O jogo reaproveita geometria estática e buffers de imagem. Qualidade, resolução e regras da partida foram mantidas.

LAN e Radmin com 15 s de compra, 70 s de ação e 45 s de C4. Após a 12ª rodada, as equipes invertem os lados e mantêm pontos, dinheiro e equipamento dos sobreviventes, exceto kits. Vence quem atingir 17 ou liderar ao fim de 24 rodadas. Empate em 12 a 12. A sala permanece aberta para revanche.
Em Configurações > Controles, clique e pressione a tecla desejada. E abre ou fecha portas. Segure E para a C4. Z solta a arma, X coleta a mais próxima e troca a arma do mesmo tipo. Durante a compra, feche a loja com B para soltar armas. Clique direito no item marcado VENDER para receber seu preço de tabela, até o limite de 10.000 CR. Itens coletados ou trazidos da rodada anterior não têm devolução direta.

## Jogar
Extraia o pacote para uma pasta gravável, mantenha os arquivos juntos e abra **Falha.exe** na raiz. Crie um atalho para esse arquivo. A v0.12 requer esta migração manual uma vez. Em LAN todos devem usar a mesma versão. Consulte JOGAR_LAN.txt.

## Jogar a distância com Radmin VPN
Os dois jogadores precisam da v0.16.0 ou superior, na mesma versão. Entrem na mesma rede privada do Radmin VPN e abram Jogar em LAN. O anfitrião deve conferir se Radmin VPN e o IPv4 26.x.x.x aparecem no seletor. Clique no endereço para trocar de rede. Crie a sala, copie o convite e envie somente aos amigos. O convidado escolhe o lado oposto, cola o convite com Ctrl + V e clica em Entrar na sala. O anfitrião inicia quando todos estiverem presentes.
Se o adaptador não aparecer, conecte a VPN e reabra o menu de LAN. A sala usa TCP 28761 no endereço escolhido. O processo que hospeda é Jogo.exe da pasta ativa A ou B. Não exponha essa porta no roteador.

## Atualizações
Ao abrir o menu e a cada 30 minutos no menu inicial, o jogo consulta o canal estável. Também é possível clicar em Verificar. Atualizar agora baixa o pacote do jogo, confere tamanho e SHA-256, testa a inicialização, ativa a nova pasta e reinicia o jogo. Mais tarde mantém o aviso no rodapé. Sem internet o modo local continua disponível. O jogo não pede login. O código e as peças editáveis ficam fora do pacote de atualização.

Se uma versão falhar logo ao abrir, o iniciador tenta a outra pasta. Para voltar manualmente, feche o jogo e troque A por B ou B por A em canal.txt se ambas existirem. O perfil fica em LocalAppData/Mezzold/Falha. O iniciador da raiz permanece estável. Mudanças incompatíveis no próprio iniciador exigiriam uma migração manual. O hash verifica integridade e a distribuição depende do controle da conta GitHub. Os executáveis não têm assinatura Authenticode.

## Desenvolvimento
No Windows com .NET Framework 4.8 e Python 3, execute compilar.ps1 com PowerShell na raiz do projeto. Os pacotes ficam em dist. Para testar, execute Jogo.exe com --test e depois --test-update dist. Os testes gráficos precisam de OpenGL. A pasta Fonte inclui os geradores Blender. O jogo usa os arquivos otimizados de dados.

## Publicar
Prepare uma versão numérica crescente no formato 0.16.0. Atualize VERSAO, VersionName em Fonte/Atualizacao.cs e os rótulos de versão em Falha.cs, Interface.cs, Sala.cs e TesteLan.cs. Se a comunicação LAN mudar, ajuste Protocol em Rede.cs. Mantenha a versão de simulação de TesteUpdate.cs superior à atual. Compile, teste e envie a alteração de VERSAO com o código para main. O fluxo publicar.yml compila e publica o jogo, o projeto, a atualização e o manifesto. Commits comuns não notificam os jogadores. Não edite anexos de versões publicadas. Corrija em versão superior.

