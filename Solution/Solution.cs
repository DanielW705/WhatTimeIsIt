namespace WhatTimeIsIt.Solution
{
    public class Solution
    {
        public string GetTimeFromNumbers(string hours, string minutes)
        {
            string output = string.Empty;
            if (string.IsNullOrEmpty(hours) || string.IsNullOrEmpty(minutes))
                throw new ArgumentException("The hour or the minutes can't be null or empty");
            if (string.IsNullOrWhiteSpace(hours) || string.IsNullOrWhiteSpace(minutes))
                throw new ArgumentException("The hour or the minutes can't be only white spaces");
            if (!int.TryParse(hours, out int numHours))
                throw new ArgumentException("The hour must be a number");
            if (!int.TryParse(minutes, out int numMinutes))
                throw new ArgumentException("The minutes must be a number");
            if (numHours < 1 || numHours > 12)
                throw new OverflowException("The hours must been in a range of 1 to 12");
            if (numMinutes < 0 || numMinutes > 60)
                throw new OverflowException("The minutes must been in a range of 0 to 60");

            output = numHours switch
            {
                1 => "one",
                2 => "two",
                3 => "three",
                4 => "four",
                5 => "five",
                6 => "six",
                7 => "seven",
                8 => "eight",
                9 => "nine",
                10 => "ten",
                11 => "eleven",
                12 => "twelve",

            };
            if (numMinutes == 0)
            {
                output = string.Concat(output, " o'clock");
            }
            else
            {
                int usableMinutes = (numMinutes <= 30 ?
                    numMinutes :
                    (60 - numMinutes));
                string minutesString = usableMinutes switch
                {
                    1 => "one",
                    2 => "two",
                    3 => "three",
                    4 => "four",
                    5 => "five",
                    6 => "six",
                    7 => "seven",
                    8 => "eight",
                    9 => "nine",
                    10 => "ten",
                    11 => "eleven",
                    12 => "twelve",
                    13 => "thirteen",
                    14 => "fourteen",
                    15 => "quarter",
                    17 => "seventeen",
                    18 => "eighteen",
                    19 => "nineteen",
                    20 => "twenty",
                    30 => "half",
                    int m when m > 20 => "twenty"
                };

                if (usableMinutes > 20 && usableMinutes % 10 != 0)
                {
                    int unit = usableMinutes % 10;
                    minutesString = string.Concat(minutesString, " ", unit switch
                    {
                        1 => "one",
                        2 => "two",
                        3 => "three",
                        4 => "four",
                        5 => "five",
                        6 => "six",
                        7 => "seven",
                        8 => "eight",
                        9 => "nine"
                    });
                }
                output = string.Concat(minutesString,
                    usableMinutes % 15 != 0 ?
                    (usableMinutes == 1 ?
                        " minute " :
                        " minutes ") : " ",
                        numMinutes <= 30 ?
                        "past ":
                        "to " 
                        , output);
            }
            return output;
        }

    }
}
