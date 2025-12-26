
package com.mog.generated;

import jakarta.xml.bind.JAXBElement;
import jakarta.xml.bind.annotation.XmlAccessType;
import jakarta.xml.bind.annotation.XmlAccessorType;
import jakarta.xml.bind.annotation.XmlElement;
import jakarta.xml.bind.annotation.XmlElementRef;
import jakarta.xml.bind.annotation.XmlType;


/**
 * <p>Java class for RouteRequest complex type.
 * 
 * <p>The following schema fragment specifies the expected content contained within this class.
 * 
 * <pre>{@code
 * <complexType name="RouteRequest">
 *   <complexContent>
 *     <restriction base="{http://www.w3.org/2001/XMLSchema}anyType">
 *       <sequence>
 *         <element name="ApiKey" type="{http://www.w3.org/2001/XMLSchema}string" minOccurs="0"/>
 *         <element name="FromLat" type="{http://www.w3.org/2001/XMLSchema}double" minOccurs="0"/>
 *         <element name="FromLng" type="{http://www.w3.org/2001/XMLSchema}double" minOccurs="0"/>
 *         <element name="Profile" type="{http://www.w3.org/2001/XMLSchema}string" minOccurs="0"/>
 *         <element name="ToLat" type="{http://www.w3.org/2001/XMLSchema}double" minOccurs="0"/>
 *         <element name="ToLng" type="{http://www.w3.org/2001/XMLSchema}double" minOccurs="0"/>
 *       </sequence>
 *     </restriction>
 *   </complexContent>
 * </complexType>
 * }</pre>
 * 
 * 
 */
@XmlAccessorType(XmlAccessType.FIELD)
@XmlType(name = "RouteRequest", namespace = "http://schemas.datacontract.org/2004/07/ProjectMiddleware", propOrder = {
    "apiKey",
    "fromLat",
    "fromLng",
    "profile",
    "toLat",
    "toLng"
})
public class RouteRequest {

    @XmlElementRef(name = "ApiKey", namespace = "http://schemas.datacontract.org/2004/07/ProjectMiddleware", type = JAXBElement.class, required = false)
    protected JAXBElement<String> apiKey;
    @XmlElement(name = "FromLat")
    protected Double fromLat;
    @XmlElement(name = "FromLng")
    protected Double fromLng;
    @XmlElementRef(name = "Profile", namespace = "http://schemas.datacontract.org/2004/07/ProjectMiddleware", type = JAXBElement.class, required = false)
    protected JAXBElement<String> profile;
    @XmlElement(name = "ToLat")
    protected Double toLat;
    @XmlElement(name = "ToLng")
    protected Double toLng;

    /**
     * Gets the value of the apiKey property.
     * 
     * @return
     *     possible object is
     *     {@link JAXBElement }{@code <}{@link String }{@code >}
     *     
     */
    public JAXBElement<String> getApiKey() {
        return apiKey;
    }

    /**
     * Sets the value of the apiKey property.
     * 
     * @param value
     *     allowed object is
     *     {@link JAXBElement }{@code <}{@link String }{@code >}
     *     
     */
    public void setApiKey(JAXBElement<String> value) {
        this.apiKey = value;
    }

    /**
     * Gets the value of the fromLat property.
     * 
     * @return
     *     possible object is
     *     {@link Double }
     *     
     */
    public Double getFromLat() {
        return fromLat;
    }

    /**
     * Sets the value of the fromLat property.
     * 
     * @param value
     *     allowed object is
     *     {@link Double }
     *     
     */
    public void setFromLat(Double value) {
        this.fromLat = value;
    }

    /**
     * Gets the value of the fromLng property.
     * 
     * @return
     *     possible object is
     *     {@link Double }
     *     
     */
    public Double getFromLng() {
        return fromLng;
    }

    /**
     * Sets the value of the fromLng property.
     * 
     * @param value
     *     allowed object is
     *     {@link Double }
     *     
     */
    public void setFromLng(Double value) {
        this.fromLng = value;
    }

    /**
     * Gets the value of the profile property.
     * 
     * @return
     *     possible object is
     *     {@link JAXBElement }{@code <}{@link String }{@code >}
     *     
     */
    public JAXBElement<String> getProfile() {
        return profile;
    }

    /**
     * Sets the value of the profile property.
     * 
     * @param value
     *     allowed object is
     *     {@link JAXBElement }{@code <}{@link String }{@code >}
     *     
     */
    public void setProfile(JAXBElement<String> value) {
        this.profile = value;
    }

    /**
     * Gets the value of the toLat property.
     * 
     * @return
     *     possible object is
     *     {@link Double }
     *     
     */
    public Double getToLat() {
        return toLat;
    }

    /**
     * Sets the value of the toLat property.
     * 
     * @param value
     *     allowed object is
     *     {@link Double }
     *     
     */
    public void setToLat(Double value) {
        this.toLat = value;
    }

    /**
     * Gets the value of the toLng property.
     * 
     * @return
     *     possible object is
     *     {@link Double }
     *     
     */
    public Double getToLng() {
        return toLng;
    }

    /**
     * Sets the value of the toLng property.
     * 
     * @param value
     *     allowed object is
     *     {@link Double }
     *     
     */
    public void setToLng(Double value) {
        this.toLng = value;
    }

}
