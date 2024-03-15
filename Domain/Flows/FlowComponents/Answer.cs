using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.Flows.FlowComponents;

public class Answer
{
    [Key]
    public int Id { get; set; }
    private string _text { get; set; }
    private DateTime _time { get; set; }
    
    public Answer(string text)
    {
        _text = text;
        _time = DateTime.Now;
    }
    public string GetText() => _text;
    public DateTime GetTime() => _time;
    
    public void SetText(string newText)
    {
        _text = newText;
    }
    
    public void SetTime(DateTime newTime)
    {
        _time = newTime;
    }
}