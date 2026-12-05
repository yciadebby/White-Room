namespace WhiteRoom.Client.Models;

public static class QuestionBank
{
    public static readonly string[] Categories = ["Abstract", "Logic", "Psychology", "Spatial"];

    public static readonly IReadOnlyDictionary<string, IReadOnlyList<PracticeQuestion>> All =
        new Dictionary<string, IReadOnlyList<PracticeQuestion>>
        {
            ["Abstract"] =
            [
                Q("What number comes next?\n2, 6, 12, 20, 30, ?", ["36", "40", "42", "44"], 2, "The gaps are +4, +6, +8, +10, so the next gap is +12."),
                Q("Which symbol completes the sequence?\n○  △  ○○  △△  ○○○  ?", ["△△△", "○○○○", "△○△", "○△○"], 0, "The shapes alternate, and each shape repeats one more time."),
                Q("A tile turns 90° clockwise each step. It points ↑, →, ↓, then…", ["↑", "←", "↗", "↓"], 1, "One more clockwise quarter-turn points left."),
                Q("Which value completes the pattern?\n3 → 9, 4 → 16, 7 → ?", ["21", "28", "49", "56"], 2, "Each value is multiplied by itself: 7 × 7 = 49."),
                Q("Find the next pair.\nAZ, BY, CX, DW, ?", ["EV", "EU", "FV", "EX"], 0, "The first letter moves forward while the second moves backward."),
                Q("Which number is the outlier?\n8, 27, 64, 100, 125", ["27", "64", "100", "125"], 2, "The others are cubes: 2³, 3³, 4³, and 5³.", 2),
                Q("Complete the sequence.\n1, 1, 2, 3, 5, 8, ?", ["11", "12", "13", "14"], 2, "Each number is the sum of the previous two."),
                Q("A cycle repeats square, circle, triangle. What is the 8th shape?", ["Square", "Circle", "Triangle", "Pentagon"], 1, "The three-shape cycle repeats; position 8 matches position 2.", 3)
            ],
            ["Logic"] =
            [
                Q("All norps are blue. Some blue things are round. Which must be true?", ["All norps are round.", "Some norps are round.", "All norps are blue.", "No blue things are norps."], 2, "Only the first premise guarantees that every norp is blue."),
                Q("Mina arrived before Jo. Jo arrived before Lee. Who arrived last?", ["Mina", "Jo", "Lee", "Cannot be known"], 2, "The order is Mina, then Jo, then Lee."),
                Q("A drawer has only red and green socks. Fewest draws to guarantee a matching-color pair?", ["2", "3", "4", "5"], 1, "With two colors, three picks guarantee at least two of one color."),
                Q("If the alarm is set, the light is on. The light is off. What follows?", ["The alarm is set.", "The alarm is not set.", "The bulb is broken.", "Nothing follows."], 1, "If setting the alarm guarantees the light, a dark light means it was not set."),
                Q("Four people each shake hands once with everyone else. How many handshakes?", ["4", "6", "8", "12"], 1, "There are 4 × 3 ÷ 2 unique pairs: 6 handshakes.", 2),
                Q("No poets are careless. Some writers are poets. What must be true?", ["All writers are careful.", "Some writers are not careless.", "No writers are careless.", "Some careless people are poets."], 1, "The writers who are poets cannot be careless."),
                Q("A bus leaves every 15 minutes. One left at 10:00. When is the next one?", ["10:05", "10:10", "10:15", "10:30"], 2, "A 15-minute interval after 10:00 is 10:15."),
                Q("A code uses each word's first letter. What does ‘Calm minds notice details’ encode?", ["CMND", "CMDS", "CMD", "CMWD"], 0, "The initials are C, M, N, D.", 3)
            ],
            ["Psychology"] =
            [
                Q("A teammate disagrees with your plan. What is a useful first response?", ["Repeat your case more forcefully.", "Ask what concern matters most to them.", "End the discussion.", "Assume they did not understand."], 1, "An open question can reveal the disagreement before you respond."),
                Q("One mistake makes you feel sure the whole task went badly. What could help check that conclusion?", ["Review only the mistake.", "Count what worked and what needs attention.", "Wait until you feel certain.", "Avoid reviewing the task."], 1, "Looking at the full evidence can counter an all-or-nothing conclusion."),
                Q("A friend seems unusually quiet. How can you respectfully check in?", ["Tell them what they are feeling.", "Ask privately how they are doing, and let them decline.", "Ask the whole group.", "Wait for an explanation."], 1, "A private invitation respects their choice about sharing."),
                Q("You feel frustrated during a difficult task. What may help you choose a response?", ["Pause, breathe, and name the frustration.", "Send the first message that comes to mind.", "Pretend the feeling is not there.", "Quit immediately."], 0, "A brief pause can create space between a feeling and an action."),
                Q("Someone changes their mind after hearing new evidence. This most directly shows…", ["Inconsistency", "Intellectual flexibility", "Avoidance", "Overconfidence"], 1, "Updating a view in response to evidence is a form of flexibility.", 2),
                Q("You have several tasks and feel overwhelmed. What is a practical first step?", ["Try to do all at once.", "Choose one small next action.", "Wait for motivation.", "Add more tasks."], 1, "A small, clear action can make the situation easier to approach."),
                Q("A colleague makes a vague request. Which follow-up is clearest?", ["Sure, whatever.", "What result would help, and when do you need it?", "You should be clearer.", "I cannot help."], 1, "Clarifying the outcome and timing makes a request actionable."),
                Q("After a stressful day, which reflection is most balanced?", ["I handled everything perfectly.", "Nothing went right.", "What was hard, and what helped even a little?", "I should not feel this way."], 2, "A balanced review can acknowledge difficulty and notice helpful responses.", 3)
            ],
            ["Spatial"] =
            [
                Q("A square is rotated 45°. How many corners does it have now?", ["3", "4", "5", "It depends on rotation"], 1, "Rotation changes orientation, not the number of corners."),
                Q("On a standard die, opposite faces sum to 7. What is opposite 2?", ["3", "4", "5", "6"], 2, "7 − 2 = 5."),
                Q("A cube is painted on every face, then cut into 8 equal cubes. How many have 3 painted faces?", ["4", "6", "8", "0"], 2, "Each of the 8 corner cubes has three painted faces.", 2),
                Q("A 3-unit by 5-unit rectangle has what perimeter?", ["8", "15", "16", "30"], 2, "Perimeter = 2 × (3 + 5) = 16 units."),
                Q("You face north, turn right, then turn around. Which direction do you face?", ["North", "South", "East", "West"], 3, "North → east → west after a half-turn."),
                Q("A 2×2 square grid contains how many squares of all sizes?", ["4", "5", "6", "8"], 1, "There are four 1×1 squares and one 2×2 square."),
                Q("A triangle is reflected across a vertical line. What stays the same?", ["Left-right orientation", "Side lengths and angles", "Position", "Color"], 1, "Reflection preserves distances and angles.", 2),
                Q("A mirror is placed to the right of the letter b. What shape is reflected?", ["b", "d", "p", "q"], 1, "A horizontal reflection reverses left and right, producing a d-like shape.", 3)
            ]
        };

    public static IReadOnlyList<PracticeQuestion> ForSession(string category, int level)
    {
        var available = All[category].Where(q => q.Difficulty <= level).ToList();
        if (available.Count < 5) available = All[category].Where(q => q.Difficulty <= Math.Min(3, level + 1)).ToList();
        var selected = available.OrderBy(_ => Random.Shared.Next()).Take(5).ToList();
        if (category == "Abstract") selected[0] = GenerateNumberPattern();
        return selected;
    }

    private static PracticeQuestion GenerateNumberPattern()
    {
        var start = Random.Shared.Next(2, 10);
        var answer = start + 35;
        var options = new[] { answer - 3, answer - 1, answer, answer + 1 }.OrderBy(_ => Random.Shared.Next()).Select(x => x.ToString()).ToArray();
        var correct = Array.IndexOf(options, answer.ToString());
        return Q($"Find the next value.\n{start}, {start + 3}, {start + 8}, {start + 15}, {start + 24}, ?", options, correct, "The gaps grow by two: +3, +5, +7, +9, then +11.", 1);
    }

    private static PracticeQuestion Q(string prompt, string[] options, int answer, string explanation, int difficulty = 1) =>
        new(prompt, options, answer, explanation, difficulty);
}
