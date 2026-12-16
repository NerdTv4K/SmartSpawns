using System;
using System.Collections.Generic;

namespace Przyjazd
{
    // Tłumaczenia na pozostałe języki gry (poza PL i EN, które są w kodzie przy Mod.T).
    // Klucz = tekst angielski z Mod.T; brak wpisu → zostaje angielski.
    // Kolejność: de, es, fr, ko, pt (brazylijski), ru, zh (uproszczony) – tak jak lista języków w grze.
    internal static class Tlumaczenia
    {
        private static readonly string[] Jezyki = { "de", "es", "fr", "ko", "pt", "ru", "zh" };
        private static Dictionary<string, string[]> slownik;

        internal static string Daj(string en, string jezyk)
        {
            try
            {
                int i = Array.IndexOf(Jezyki, jezyk);
                if (i < 0) return en;
                if (slownik == null) slownik = Zbuduj();
                return slownik.TryGetValue(en, out var t) && i < t.Length && !string.IsNullOrEmpty(t[i]) ? t[i] : en;
            }
            catch { return en; }
        }

        private static void D(Dictionary<string, string[]> d, string en, params string[] t) => d[en] = t;

        private static Dictionary<string, string[]> Zbuduj()
        {
            var d = new Dictionary<string, string[]>();
            D(d, "Welcome to {0}!", "Willkommen bei {0}!", "¡Bienvenido a {0}!", "Bienvenue dans {0} !", "{0}에 오신 것을 환영합니다!", "Bem-vindo ao {0}!", "Добро пожаловать в {0}!", "欢迎使用 {0}！");
            D(d, "{0} – updated to {1}", "{0} – aktualisiert auf {1}", "{0}: actualizado a {1}", "{0} – mis à jour en {1}", "{0} – {1}(으)로 업데이트됨", "{0} – atualizado para {1}", "{0} – обновлено до {1}", "{0} 已更新到 {1}");
            D(d, "Welcome to NerdTV mods!", "Willkommen bei den NerdTV-Mods!", "¡Bienvenido a los mods de NerdTV!", "Bienvenue dans les mods NerdTV !", "NerdTV 모드에 오신 것을 환영합니다!", "Bem-vindo aos mods da NerdTV!", "Добро пожаловать в моды NerdTV!", "欢迎使用 NerdTV 模组！");
            D(d, "NerdTV mods – what's new", "NerdTV-Mods – was ist neu", "Mods de NerdTV: novedades", "Mods NerdTV – nouveautés", "NerdTV 모드 – 새로운 점", "Mods da NerdTV – novidades", "Моды NerdTV – что нового", "NerdTV 模组——更新内容");
            D(d, "What's new:", "Neu:", "Novedades:", "Nouveautés :", "새로운 점:", "Novidades:", "Что нового:", "更新内容：");
            D(d, "New", "Neu", "Nuevo", "Nouveau", "신규", "Novo", "Новый", "新");
            D(d, "Remind me later", "Später erinnern", "Recordármelo más tarde", "Me le rappeler plus tard", "나중에 알림", "Lembrar depois", "Напомнить позже", "稍后提醒");
            D(d, "Don't show again", "Nicht mehr anzeigen", "No volver a mostrar", "Ne plus afficher", "다시 보지 않기", "Não mostrar novamente", "Больше не показывать", "不再显示");
            D(d, "First version.", "Erste Version.", "Primera versión.", "Première version.", "첫 번째 버전.", "Primeira versão.", "Первая версия.", "第一个版本。");
            D(d, "• First version.", "• Erste Version.", "• Primera versión.", "• Première version.", "• 첫 번째 버전.", "• Primeira versão.", "• Первая версия.", "• 第一个版本。");
            D(d, "New residents appear off screen near their home instead of all at the entry on the map edge.",
                "Neue Einwohner erscheinen außerhalb des Bildschirms nahe ihrem Zuhause statt alle an der Einfahrt am Kartenrand.",
                "Los nuevos residentes aparecen fuera de pantalla cerca de su casa en lugar de todos en la entrada del borde del mapa.",
                "Les nouveaux habitants apparaissent hors écran près de leur logement au lieu de tous à l'entrée au bord de la carte.",
                "새 주민이 모두 맵 가장자리 진입로가 아니라 화면 밖 집 근처에 나타납니다.",
                "Novos moradores aparecem fora da tela perto de casa em vez de todos na entrada na borda do mapa.",
                "Новые жители появляются за пределами экрана рядом с домом, а не все у въезда на краю карты.",
                "新居民在屏幕外的住宅附近出现，而不是全部出现在地图边缘的入口。");
            D(d, "Arrival of new residents", "Ankunft neuer Einwohner", "Llegada de nuevos residentes", "Arrivée des nouveaux habitants", "새 주민의 도착", "Chegada de novos moradores", "Прибытие новых жителей", "新居民的到来");
            D(d, "Hidden arrival of new residents", "Unsichtbare Ankunft neuer Einwohner", "Llegada invisible de nuevos residentes", "Arrivée invisible des nouveaux habitants", "새 주민의 보이지 않는 도착", "Chegada invisível de novos moradores", "Незаметное прибытие новых жителей", "新居民隐形到达");
            D(d, "New families don't all appear at the entry on the map edge and drive across the whole city. If the home is off screen, the family simply lives there; if the home is visible, they arrive from a nearby spot you can't see. Less congestion at entries and less route calculation.",
                "Neue Familien erscheinen nicht alle an der Einfahrt am Kartenrand und fahren nicht durch die ganze Stadt. Liegt das Zuhause außerhalb des Bildschirms, wohnt die Familie sofort dort; ist es sichtbar, kommt sie von einem nahen Ort, den man nicht sieht. Weniger Stau an Einfahrten und weniger Routenberechnung.",
                "Las nuevas familias no aparecen todas en la entrada del borde del mapa ni cruzan toda la ciudad. Si la casa está fuera de pantalla, la familia ya vive allí; si la casa se ve, llega desde un punto cercano que no se ve. Menos atascos en las entradas y menos cálculo de rutas.",
                "Les nouvelles familles n'apparaissent plus toutes à l'entrée au bord de la carte et ne traversent plus toute la ville. Si le logement est hors écran, la famille y habite tout de suite ; s'il est visible, elle arrive d'un endroit proche qu'on ne voit pas. Moins de bouchons aux entrées et moins de calcul d'itinéraires.",
                "새 가족이 모두 맵 가장자리 진입로에 나타나 도시 전체를 가로지르지 않습니다. 집이 화면 밖이면 가족이 바로 입주하고, 집이 보이면 보이지 않는 근처 장소에서 도착합니다. 진입로 정체와 경로 계산이 줄어듭니다.",
                "Novas famílias não aparecem todas na entrada na borda do mapa nem atravessam a cidade inteira. Se a casa está fora da tela, a família já mora lá; se a casa está visível, chega de um ponto próximo que não se vê. Menos congestionamento nas entradas e menos cálculo de rotas.",
                "Новые семьи не появляются все у въезда на краю карты и не едут через весь город. Если дом за пределами экрана, семья сразу в нём живёт; если дом виден, она приезжает из ближайшего места, которого не видно. Меньше пробок на въездах и меньше расчёта маршрутов.",
                "新家庭不再全部出现在地图边缘的入口并穿越整座城市。如果住宅在屏幕外，家庭直接入住；如果住宅可见，则从附近看不见的地点到达。入口拥堵更少，路线计算更少。");
            D(d, "In the game every new family appears at the entry on the map edge and drives across the whole city to its home – hence crowds and jams at entries and a lot of route calculation. With this mod the family appears where you're not looking: right at home or a short way from it, off screen.",
                "Im Spiel erscheint jede neue Familie an der Einfahrt am Kartenrand und fährt durch die ganze Stadt nach Hause – daher Gedränge und Staus an den Einfahrten und viel Routenberechnung. Mit dieser Mod erscheint die Familie dort, wo du nicht hinschaust: direkt zu Hause oder ein Stück davon entfernt, außerhalb des Bildschirms.",
                "En el juego cada nueva familia aparece en la entrada del borde del mapa y cruza toda la ciudad hasta su casa: de ahí las multitudes y atascos en las entradas y mucho cálculo de rutas. Con este mod la familia aparece donde no estás mirando: directamente en casa o a poca distancia, fuera de pantalla.",
                "Dans le jeu, chaque nouvelle famille apparaît à l'entrée au bord de la carte et traverse toute la ville jusqu'à son logement – d'où la foule et les bouchons aux entrées et beaucoup de calcul d'itinéraires. Avec ce mod, la famille apparaît là où vous ne regardez pas : directement chez elle ou un peu plus loin, hors écran.",
                "게임에서는 모든 새 가족이 맵 가장자리 진입로에 나타나 도시 전체를 가로질러 집으로 갑니다. 그래서 진입로에 인파와 정체가 생기고 경로 계산이 많아집니다. 이 모드를 쓰면 가족이 당신이 보지 않는 곳, 즉 집 안이나 집에서 조금 떨어진 화면 밖에 나타납니다.",
                "No jogo, cada nova família aparece na entrada na borda do mapa e atravessa a cidade inteira até sua casa – daí as multidões e congestionamentos nas entradas e muito cálculo de rotas. Com este mod a família aparece onde você não está olhando: direto em casa ou a uma curta distância, fora da tela.",
                "В игре каждая новая семья появляется у въезда на краю карты и едет через весь город домой – отсюда толпы и пробки на въездах и много расчёта маршрутов. С этим модом семья появляется там, куда вы не смотрите: сразу дома или недалеко от него, за пределами экрана.",
                "在游戏中，每个新家庭都会出现在地图边缘的入口，然后穿越整座城市回家——因此入口处人群拥挤、交通堵塞，路线计算量大。使用此模组后，家庭会出现在你没看的地方：直接在家里，或在屏幕外离家不远处。");
            D(d, "Separate lanes at the map edge",
                "Getrennte Spuren am Kartenrand",
                "Carriles separados en el borde del mapa",
                "Voies séparées au bord de la carte",
                "맵 가장자리 차로 분리",
                "Faixas separadas na borda do mapa",
                "Раздельные полосы на краю карты",
                "地图边缘分道行驶");
            D(d, "People and deliveries no longer start on the same lanes of the entry road. People start on the pavement and their cars pull out from the side of the road. Delivery trucks start on the other half of the lanes, so they don't block each other. If there is only one lane, nothing changes.",
                "Menschen und Lieferungen starten auf der Einfahrtsstraße nicht mehr auf denselben Spuren. Menschen starten auf dem Gehweg, ihre Autos fahren vom Straßenrand los. Lieferwagen starten auf der anderen Hälfte der Spuren, so blockieren sie sich nicht gegenseitig. Bei nur einer Spur ändert sich nichts.",
                "Las personas y las entregas ya no empiezan en los mismos carriles de la carretera de entrada. Las personas empiezan en la acera y sus coches salen desde el borde de la calzada. Los camiones de reparto empiezan en la otra mitad de los carriles, así no se bloquean. Si solo hay un carril, nada cambia.",
                "Les personnes et les livraisons ne partent plus sur les mêmes voies de la route d'entrée. Les personnes partent du trottoir et leurs voitures démarrent au bord de la route. Les camions de livraison partent de l'autre moitié des voies, ils ne se bloquent donc plus. S'il n'y a qu'une voie, rien ne change.",
                "진입 도로에서 사람과 배송 차량이 더 이상 같은 차로에서 출발하지 않습니다. 사람은 보도에서 출발하고 차는 길가에서 출발합니다. 배송 트럭은 나머지 절반의 차로에서 출발하므로 서로 막지 않습니다. 차로가 하나뿐이면 바뀌는 것이 없습니다.",
                "Pessoas e entregas não começam mais nas mesmas faixas da via de entrada. As pessoas começam na calçada e seus carros saem da beira da rua. Os caminhões de entrega começam na outra metade das faixas, assim não se bloqueiam. Se houver só uma faixa, nada muda.",
                "Люди и доставка больше не начинают путь на одних и тех же полосах въезда. Люди начинают на тротуаре, а их машины выезжают от края дороги. Грузовики начинают на другой половине полос, поэтому они не мешают друг другу. Если полоса одна, ничего не меняется.",
                "在入口道路上，人员和货运不再从相同车道出发。人员从人行道出发，他们的汽车从路边驶出。货车从另一半车道出发，互不阻挡。如果只有一条车道，则没有变化。");
            D(d, "• Tourists and through traffic still arrive, but at the map edge people and delivery trucks use separate lanes.\n• Options → Smart Spawns – turn each part on or off.",
                "• Touristen und Durchgangsverkehr kommen weiterhin, aber am Kartenrand nutzen Menschen und Lieferwagen getrennte Spuren.\n• Optionen → Smart Spawns – jeden Teil ein- oder ausschalten.",
                "• Los turistas y el tráfico de paso siguen llegando, pero en el borde del mapa las personas y los camiones usan carriles separados.\n• Opciones → Smart Spawns: activar o desactivar cada parte.",
                "• Les touristes et le trafic de transit arrivent toujours, mais au bord de la carte les personnes et les camions utilisent des voies séparées.\n• Options → Smart Spawns – activer ou désactiver chaque partie.",
                "• 관광객과 통과 교통은 계속 들어오지만, 맵 가장자리에서 사람과 배송 트럭이 서로 다른 차로를 사용합니다.\n• 옵션 → Smart Spawns – 각 기능 켜기/끄기.",
                "• Turistas e tráfego de passagem continuam chegando, mas na borda do mapa pessoas e caminhões usam faixas separadas.\n• Opções → Smart Spawns – ligar ou desligar cada parte.",
                "• Туристы и транзит по-прежнему приезжают, но на краю карты люди и грузовики едут по разным полосам.\n• Настройки → Smart Spawns – включить или выключить каждую часть.",
                "• 游客和过境交通仍会到来，但在地图边缘，人员和货车使用不同车道。\n• 选项 → Smart Spawns – 可分别开启或关闭各项功能。");
            return d;
        }
    }
}
