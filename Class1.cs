using System;

class Student
{
    private string[] Names;
    public Student(int size)
    {
        Names = new string[size];
        for (int i = 0; i < size; i++)
            Names[i] = "無名氏";
    }
    public string this[int pos]
    {
        get
        {
            return Names[pos];
        }
        set
        {
            Names[pos] = value;
        }
    }
}
