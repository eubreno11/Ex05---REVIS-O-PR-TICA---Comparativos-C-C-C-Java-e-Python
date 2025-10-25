import java.util.*;

public class quadrado {
    public static void main(String[] args) {
      Scanner scanner = new Scanner (System.in);
      
      int numero;
      System.out.println("Digite um número inteiro: ");
      numero = scanner.nextInt();
      
      int quadrado = numero * numero;
      
      System.out.println("O quadrado do seu número é " + quadrado);
  }
}