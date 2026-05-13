namespace PiedTeam_NET1_2.Buoi1;

class Program
{
    static void Main(string[] args)
    {
        //Có bao nhiêu kiểu khi mà ta hc lập trình
        //Premitive
        
        //Value Type (Primitive) và Reference Type (Object)
        /*
          Các Value Type trong C# (kèm kích thước mặc định trên .NET, tính theo byte
         */

        int a = 3;
        int b = 2;
        int c = a + b;
        
        Console.WriteLine("Hello, World!");
        Console.WriteLine(c);
        
        //Khi mở một cái biến được khởi tạo 
        //Giảng k hơn bên dươới
        
        //Reference Type
            //String
            //array
            //class: Student, Person
            //interface
            
        //Class và Object khác nhau chỗ nào
            //Object chứa Class (An Said)
            //Object là 1 thể hiện của 1 class (instance). Ví dụ khi nhắc tới class học sinh
            //thì nó chỉ là 1 bản thiết kế, còn khi nhắc tới và 1 học sinh cụ thể như An, thì 
            // là 1 object của học sinh
            //thì chúng ta sẽ có các the hien nhu la: Hoc sinh Tan, hoc sinh Binh
            //Class co the coi nhu la 1 cai khuon
                //cai khuon nay ben trong co thuoc tinh phuong thuc
                
            //Khi lưu ValueType thì có mấy vùng nhớ được sử dụng
            int d = 3; //Biến d là 1 biến cục bộ
            
            //Theo mọi nguời 1 biến có kiểu là ValueType co duoc ton tai trong HEAP khong
                //De danh xiu nua giai quyet
                // --> Co, khi khai bao 1 field co kieu la Value Type nam trong Class
        
            //Class Student {
            //  name
            //  age
            //}
            //Student tan = new Student();
            
            //Student p1 = new Student()
            //Student p2 = p1
    }
}