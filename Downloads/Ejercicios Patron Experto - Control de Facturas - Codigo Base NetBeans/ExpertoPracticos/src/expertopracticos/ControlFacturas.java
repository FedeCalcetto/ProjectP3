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
public class ControlFacturas {
    
    private static ControlFacturas instancia = new ControlFacturas();

    private ArrayList<Factura> facturas = new ArrayList();
    
    
    public static ControlFacturas getInstancia() {
        return instancia;
    }

    private ControlFacturas() {
    }
    
    public void agregar(Factura c){
        facturas.add(c);
    }

    public ArrayList<Factura> getFacturas() {
        return facturas;
    }
    
   
    

    
}
