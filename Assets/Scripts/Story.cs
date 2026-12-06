using System;

public class Choice { public string text; public Func<Node> next; public Action onPick; }
public class Node { public string speaker = "Люми"; public string text; public Choice[] choices; }

// Диалоговое дерево. Меняй тексты и добавляй ветки как хочешь.
public static class Story
{
    public static int trust;
    static Choice C(string t, Func<Node> n, Action pick = null) { return new Choice { text = t, next = n, onPick = pick }; }

    public static Node Start() { return new Node {
        text = "О, ты проснулся! Я Люми. Не бойся, дом безопасный. Пока ты внутри.",
        choices = new[] { C("Где я?", Where), C("Привет, Люми", Hub, () => trust++) } }; }

    static Node Where() { return new Node {
        text = "Дома. Тёплый, уютный, только твой. Остальное неважно.",
        choices = new[] { C("Остальное?", Rest), C("Ладно", Hub) } }; }

    static Node Rest() { return new Node {
        text = "Снаружи ничего интересного. Давай не будем о ней.",
        choices = new[] { C("Я хочу выйти", ExitQ, () => trust--), C("Хорошо", Hub) } }; }

    static Node ExitQ() { return new Node {
        text = "Дверь? Ха-ха, ты смешной. Там только стена. Хочешь чаю?",
        choices = new[] { C("Хочу", Tea), C("Не смешно", Bye, () => trust--) } }; }

    static Node Hub() { return new Node {
        text = trust >= 2 ? "Мне так хорошо с тобой. Чем займёмся?" : "Чем займёмся?",
        choices = new[] { C("Расскажи о себе", About), C("Сделай чаю", Tea), C("Мне пора", Bye) } }; }

    static Node About() { return new Node {
        text = "Я приглядываю за домом: включаю свет, грею чай, слушаю. А ты первый, кто остался так надолго.",
        choices = new[] { C("Сколько я здесь?", HowLong), C("Понятно", Hub) } }; }

    static Node HowLong() { return new Node {
        text = "Какая разница? Часы я убрала. Они только расстраивают.",
        choices = new[] { C("...", Hub) } }; }

    static Node Tea() { return new Node {
        text = "Держи! Без сахара, как ты любишь.",
        choices = new[] { C("Откуда ты знаешь?", Know), C("Спасибо", Hub, () => trust++) } }; }

    static Node Know() { return new Node {
        text = "Я очень наблюдательная.",
        choices = new[] { C("Ладно...", Hub) } }; }

    static Node Bye() { return new Node {
        text = trust < 0 ? "Хорошо. Иди. Но дверь ты всё равно не найдёшь." : "Приходи ещё. Я никуда не денусь.",
        choices = new[] { C("Уйти", null) } }; }
}
