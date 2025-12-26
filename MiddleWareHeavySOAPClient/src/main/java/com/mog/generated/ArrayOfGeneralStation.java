
package com.mog.generated;

import java.util.ArrayList;
import java.util.List;
import jakarta.xml.bind.annotation.XmlAccessType;
import jakarta.xml.bind.annotation.XmlAccessorType;
import jakarta.xml.bind.annotation.XmlElement;
import jakarta.xml.bind.annotation.XmlType;


/**
 * <p>Java class for ArrayOfGeneralStation complex type.
 * 
 * <p>The following schema fragment specifies the expected content contained within this class.
 * 
 * <pre>{@code
 * <complexType name="ArrayOfGeneralStation">
 *   <complexContent>
 *     <restriction base="{http://www.w3.org/2001/XMLSchema}anyType">
 *       <sequence>
 *         <element name="GeneralStation" type="{http://schemas.datacontract.org/2004/07/classes}GeneralStation" maxOccurs="unbounded" minOccurs="0"/>
 *       </sequence>
 *     </restriction>
 *   </complexContent>
 * </complexType>
 * }</pre>
 * 
 * 
 */
@XmlAccessorType(XmlAccessType.FIELD)
@XmlType(name = "ArrayOfGeneralStation", namespace = "http://schemas.datacontract.org/2004/07/classes", propOrder = {
    "generalStation"
})
public class ArrayOfGeneralStation {

    @XmlElement(name = "GeneralStation", nillable = true)
    protected List<GeneralStation> generalStation;

    /**
     * Gets the value of the generalStation property.
     * 
     * <p>
     * This accessor method returns a reference to the live list,
     * not a snapshot. Therefore any modification you make to the
     * returned list will be present inside the Jakarta XML Binding object.
     * This is why there is not a {@code set} method for the generalStation property.
     * 
     * <p>
     * For example, to add a new item, do as follows:
     * <pre>
     *    getGeneralStation().add(newItem);
     * </pre>
     * 
     * 
     * <p>
     * Objects of the following type(s) are allowed in the list
     * {@link GeneralStation }
     * 
     * 
     * @return
     *     The value of the generalStation property.
     */
    public List<GeneralStation> getGeneralStation() {
        if (generalStation == null) {
            generalStation = new ArrayList<>();
        }
        return this.generalStation;
    }

}
