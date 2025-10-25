import java.util.*;

public class tabuada {
    public static void main(String[] args) {
      int numero;
      Scanner scanner = new Scanner (System.in);
      
      System.out.print("Informe o número para a tabuada: ");
      numero = scanner.nextInt();

      System.out.println("--- Tabuada do " + numero + " ---");
      
      for (int i = 1; i <= 10; i++) {
      System.out.println(numero + " x " + i + " = " + (numero * i));
        }
  }
}