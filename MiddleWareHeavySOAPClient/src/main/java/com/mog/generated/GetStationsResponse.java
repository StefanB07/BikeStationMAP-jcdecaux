
package com.mog.generated;

import jakarta.xml.bind.JAXBElement;
import jakarta.xml.bind.annotation.XmlAccessType;
import jakarta.xml.bind.annotation.XmlAccessorType;
import jakarta.xml.bind.annotation.XmlElementRef;
import jakarta.xml.bind.annotation.XmlRootElement;
import jakarta.xml.bind.annotation.XmlType;


/**
 * <p>Java class for anonymous complex type.
 * 
 * <p>The following schema fragment specifies the expected content contained within this class.
 * 
 * <pre>{@code
 * <complexType>
 *   <complexContent>
 *     <restriction base="{http://www.w3.org/2001/XMLSchema}anyType">
 *       <sequence>
 *         <element name="GetStationsResult" type="{http://schemas.datacontract.org/2004/07/classes}ArrayOfGeneralStation" minOccurs="0"/>
 *       </sequence>
 *     </restriction>
 *   </complexContent>
 * </complexType>
 * }</pre>
 * 
 * 
 */
@XmlAccessorType(XmlAccessType.FIELD)
@XmlType(name = "", propOrder = {
    "getStationsResult"
})
@XmlRootElement(name = "GetStationsResponse")
public class GetStationsResponse {

    @XmlElementRef(name = "GetStationsResult", namespace = "http://tempuri.org/", type = JAXBElement.class, required = false)
    protected JAXBElement<ArrayOfGeneralStation> getStationsResult;

    /**
     * Gets the value of the getStationsResult property.
     * 
     * @return
     *     possible object is
     *     {@link JAXBElement }{@code <}{@link ArrayOfGeneralStation }{@code >}
     *     
     */
    public JAXBElement<ArrayOfGeneralStation> getGetStationsResult() {
        return getStationsResult;
    }

    /**
     * Sets the value of the getStationsResult property.
     * 
     * @param value
     *     allowed object is
     *     {@link JAXBElement }{@code <}{@link ArrayOfGeneralStation }{@code >}
     *     
     */
    public void setGetStationsResult(JAXBElement<ArrayOfGeneralStation> value) {
        this.getStationsResult = value;
    }

}
