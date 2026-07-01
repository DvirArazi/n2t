class Program
{
  static void Main(string[] args)
  {
    string filePath = args

    var symbols = new Dictionary<string, ushort>();
    var lines = new LinkedList<string>(
      File
        .ReadAllText("assembly.asm")
        .Replace(" ", "").Replace("\t", "").Split('\n')
        .Where(line => line.Length != 0 && !line.StartsWith('\n') && !line.StartsWith("//"))
        .Select(line => line.Split("//")[0])
    );

    // first pass
    {
      var node = lines.First;
      ushort lineIndex = 0;

      while (node != null)
      {
        var next = node.Next;
        var line = node.Value;

        if (line[0] == '(')
        {
          symbols.Add(line[1..^1], lineIndex);
          lines.Remove(node);
        }
        else
        {
          lineIndex++;
        }

        node = next;
      }
    }

    ushort[] binaryLines = new ushort[lines.Count];

    // second pass
    {
      ushort nextValue = 16;
      LinkedListNode<string>? node = lines.First;
      ushort lineIndex = 0;
      while (node != null)
      {
        var line = node.Value;

        // a instruction
        if (line[0] == '@')
        {
          string xxx = line[1..];
          if (char.IsLetter(line[1]))
          {
            ushort? value = symbols.TryGetValue(xxx, out ushort v) ? v : null;
            if (value == null)
            {
              value = nextValue;
              symbols.Add(xxx, (ushort)value);
              nextValue++;
            }

            binaryLines[lineIndex] = (ushort)value;
          }
          else
          {
            binaryLines[lineIndex] = ushort.Parse(xxx);
          }
        }
        // c instruction
        else
        {
          string dest = "";
          string comp = "";
          string jump = "";

          string[] parts = line.Split('=');

          if (parts.Length > 1)
          {
            dest = parts[0];
            parts[0] = parts[1];
          }

          parts = parts[0].Split(';');

          if (parts.Length > 1)
          {
            jump = parts[1];
          }

          comp = parts[0];

          binaryLines[lineIndex] = (ushort)(
            0b111 << 13 |
            DestToBinary(dest) << 6 |
            CompToBinary(comp) << 3 |
            JumpToBinary(jump)
          );
        }

        node = node.Next;
        lineIndex++;
      }
    }

    foreach (ushort line in binaryLines)
    {
      Console.WriteLine($"{line:B}".PadLeft(16, '0'));
    }


  }

  static ushort DestToBinary(string dest)
  {
    ushort binary = 0b000;

    int i = 0;

    if (dest.Length < i && dest[i] == 'A')
    {
      binary = 0b100;
      i++;
    }

    if (dest.Length < i && dest[i] == 'D')
    {
      binary += 0b010;
      i++;
    }

    if (dest.Length < i && dest[i] == 'M')
    {
      binary += 0b001;
    }

    return binary;
  }

  static ushort CompToBinary(string comp)
  {
    return comp switch
    {
      "0" => 0b0101010,
      "1" => 0b0111111,
      "-1" => 0b0111010,
      "D" => 0b0001100,
      "A" => 0b0110000,
      "M" => 0b1110000,
      "!D" => 0b0001101,
      "!A" => 0b0110001,
      "!M" => 0b1110001,
      "-D" => 0b0001111,
      "-A" => 0b0110011,
      "-M" => 0b1110011,
      "D+1" => 0b0011111,
      "A+1" => 0b0110111,
      "M+1" => 0b1110111,
      "D-1" => 0b0001110,
      "A-1" => 0b0110010,
      "M-1" => 0b1110010,
      "D+A" => 0b0000010,
      "D+M" => 0b1000010,
      "D-A" => 0b0010011,
      "D-M" => 0b1010011,
      "A-D" => 0b0000111,
      "M-D" => 0b1000111,
      "D&A" => 0b0000000,
      "D&M" => 0b1000000,
      "D|A" => 0b0010101,
      "D|M" => 0b1010101,
      _ => throw new ArgumentException($"Invalid comp: {comp}")
    };
  }

  static ushort JumpToBinary(string jump)
  {
    return jump switch
    {
      "JGT" => 0b001,
      "JEQ" => 0b000,
      "JGE" => 0b011,
      "JLT" => 0b110,
      "JNE" => 0b101,
      "JLE" => 0b110,
      "JMP" => 0b111,
      _ => 0b000
    };
  }
}