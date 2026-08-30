using System.Text;

public class RailFenceCipher
{
    public RailFenceCipher(int rails)
    {
        this.rails = rails;
    }

    private int rails;

    public string Encode(string input)
    {
        string[] builders = DisassembleInput(input);

        return 
            builders
                .Aggregate(
                    new StringBuilder(), 
                    (result, builder) => result.Append(builder))
                .ToString();
    }

    public string Decode(string input)
    {
        int[] numbers = DisassembleInput(input)
            .Select(builder => builder.Length)
            .ToArray();

        int start = 0;
        string[] builders = numbers
            .Select(number =>
                {
                    int end = start + number;
                    string result = input[start..end];
                    start += number;
                    return result;
                })
            .ToArray();


        StringBuilder builder = new StringBuilder();

        int rail = 0;
        int[] indexs = new int[rails];
        bool is_reversal = false;
        while (builder.Length < input.Length)
        {
            int index = indexs[rail];
            char c = builders[rail][index];
            builder.Append(c);

            if (rail == 0)
            {
                is_reversal = false;
            }
            else if (rail == rails - 1)
            {
                is_reversal = true;
            }

            indexs[rail]++;
            rail = !is_reversal ?
                rail + 1 :
                rail - 1;
        }

        return builder.ToString();
    }

    private string[] DisassembleInput(string input)
    {
        StringBuilder[] builders = new StringBuilder[rails];
        builders = builders.Select(builder => builder = new StringBuilder()).ToArray();

        int rail = 0;
        bool is_reversal = false;

        for (int index = 0; index < input.Length; index++)
        {
            builders[rail].Append(input[index]);

            if (rail == 0)
            {
                is_reversal = false;
            }
            else if (rail == rails - 1)
            {
                is_reversal = true;
            }

            rail =
                !is_reversal ?
                rail + 1 :
                rail - 1;
        }

        return builders
            .Select(builder => builder.ToString())
            .ToArray();
    }
}