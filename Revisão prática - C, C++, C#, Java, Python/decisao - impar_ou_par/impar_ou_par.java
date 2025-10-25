import java.util.*;

public class impar_ou_par {
    public static void main(String[] args) {
      Scanner scanner = new Scanner(System.in);
      
      int numero;
      System.out.println("Digite um número inteiro: ");
      numero = scanner.nextInt();
      
      if (numero % 2 == 0){
        System.out.println("\nSeu número é par.");
        
      }
      
      else if (numero % 2 == 1){
        System.out.println("\nSeu número é ímpar.");
      }
    }
}