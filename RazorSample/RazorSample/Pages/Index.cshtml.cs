//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.RazorPages;

//namespace RazorSample.Pages
//{
//    public class IndexModel : PageModel
//    {
////課題1
//public string Message { get; set; }
//public void OnGet()
//{
//    Message = "Hello, World";
//}
//課題2
//[BindProperty]
//public string UserName { get; set; }

//public string ResponseMessage { get; set; }

//public void OnGet()
//{
//    ResponseMessage = "アンケートにご協力ください";
//}

//public void OnPost()
//{
//    if (!string.IsNullOrEmpty(UserName))
//    {
//        ResponseMessage = $"{UserName}さん、回答ありがとうございました！";
//    }
//}
//課題3
//        [BindProperty]
//        public string MyHand {  get; set; }
//        //自分の手
//        public string CpuHand { get; set; }
//        //CPUの手
//        public string Result {  get; set; }

//        public void OnGet() 
//        {
//            Result = "自分の手を選んでね！";
//        }

//        public void OnPost() 
//        {
//            string[] hands = { "グー", "チョキ", "パー"};
//            CpuHand = hands[new Random().Next(3)];

//            if (MyHand == CpuHand)
//            {
//                Result = "あいこです。";
//            } 
//            else if ((MyHand == "グー" && CpuHand == "チョキ")　||(MyHand == "チョキ" && CpuHand == "パー") || (MyHand == "パー" && CpuHand == "グー"))
//            {
//                Result = "あなたの勝ちです。おめでとう！";
//            }
//            else
//            {
//                Result = "あなたの負けです。";
//            }
//        }
//    }
//}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel : PageModel
{
    [BindProperty]
    public double Num1 { get; set; } // 1つ目の数字

    [BindProperty]
    public double Num2 { get; set; } // 2つ目の数字

    public double Answer { get; set; } // 計算結果
    public bool ShowResult { get; set; } = false;

    public void OnPostAdd() { Answer = Num1 + Num2; ShowResult = true; }
    public void OnPostSub() { Answer = Num1 - Num2; ShowResult = true; }
    public void OnPostMul() { Answer = Num1 * Num2; ShowResult = true; }
    public void OnPostDiv()
    {
        if (Num2 != 0) Answer = Num1 / Num2;
        ShowResult = true;
    }
}