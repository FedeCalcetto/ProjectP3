/*
 * To change this license header, choose License Headers in Project Properties.
 * To change this template file, choose Tools | Templates
 * and open the template in the editor.
 */
package expertopracticos;

import java.util.ArrayList;

/**
 *
 * @author magda
 */
public class ControlClientes {
    
    private static ControlClientes instancia = new ControlClientes();

    private ArrayList<Cliente> clientes = new ArrayList();
    
    public static ControlClientes getInstancia() {
        return instancia;
    }

    private ControlClientes() {
    }

    public ArrayList<Cliente> getClientes() {
        return clientes;
    }
    
    
    public void agregar(Cliente c){
        clientes.add(c);
    }
    
   
    
   

    
}
