using System;

import java.time.LocalDateTime;
import utils.SequentialFileReader;

public class Satellite implements SequentialFileReader {


    private String objectName;
	private String objectId;
	private LocalDateTime epoch;
    private double meanMotion;
    private double eccentricity;
    private double inclination;
	private double raan;
	private double argumentPericenter;
	

@Override
    public void readData(String[] data)
{
    this.objectName = data[0];
    this.objectId = data[1];
    this.epoch = LocalDateTime.parse(data[2]);
    this.meanMotion = Double.parseDouble(data[3]);
    this.eccentricity = Double.parseDouble(data[4]);
    this.inclination = Double.parseDouble(data[5]);
    this.raan = Double.parseDouble(data[6]);
    this.argumentPericenter = Double.parseDouble(data[7]);

}


@Override
    public String toString()
{
    return "Satellite[" +
            "objectName='" + objectName + '\'' +
            ", objectId='" + objectId + '\'' +
            ", epoch=" + epoch +
            ", inclination=" + inclination +
            ", raan=" + raan +
            ", eccentricity=" + eccentricity +
            ", argumentPericenter=" + argumentPericenter +
            ", meanMotion=" + meanMotion +
            ']';
}
}
