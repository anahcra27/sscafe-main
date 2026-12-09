
import { useEffect, useState } from "react";
import { Coffee, MapPin, Truck } from "lucide-react";
import "./AboutUs.css";

interface AboutUsData {
  id: number;
  title: string;
  description: string;
  imageUrl: string;
  isActive: boolean;
}

const API_URL = import.meta.env.VITE_API_BASE_URL;

const features = [
  {
    icon: <Coffee size={32} />,
    title: "Quality Coffee",
    description: "Fresh and rich coffee made with quality ingredients.",
  },
  {
    icon: <MapPin size={32} />,
    title: "Our Branches",
    description: "Visit our coffee shops and enjoy your favorite coffee.",
  },
  {
    icon: <Truck size={32} />,
    title: "Free Delivery",
    description: "Get your favorite coffee delivered to your doorstep.",
  },
];

function AboutUs() {
  const [about, setAbout] = useState<AboutUsData | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    const fetchAboutUs = async () => {
      try {
        const response = await fetch(`${API_URL}/api/AboutUs/active`);

        if (!response.ok) {
          throw new Error(
            response.status === 404
              ? "About Us content is not available."
              : "Unable to load About Us information."
          );
        }

        const data: AboutUsData = await response.json();
        setAbout(data);
      } catch (err) {
        setError(
          err instanceof Error ? err.message : "Something went wrong."
        );
      } finally {
        setLoading(false);
      }
    };

    fetchAboutUs();
  }, []);

  if (loading) {
    return (
      <section className="about-section" id="about">
        <p>Loading About Us...</p>
      </section>
    );
  }

  if (error || !about) {
    return (
      <section className="about-section" id="about">
        <p>{error || "About Us information not found."}</p>
      </section>
    );
  }

  return (
    <section className="about-section" id="about">

      <div className="about-heading">
        <span>ABOUT US</span>
        <h2>WHY CHOOSE US</h2>
      </div>

      <div className="about-container">

        <div className="about-image">
          <img
            src={about.imageUrl}
            alt={about.title}
          />
        </div>

        <div className="about-content">

          <h3>{about.title}</h3>

          <p>{about.description}</p>

          <a href="#menu" className="about-btn">
            Read More
          </a>

          <div className="about-features">
            {features.map((feature, index) => (
              <div className="about-feature-card" key={index}>
                <div className="about-feature-icon">
                  {feature.icon}
                </div>

                <h4>{feature.title}</h4>
                <p>{feature.description}</p>
              </div>
            ))}
          </div>

        </div>
      </div>
    </section>
  );
}

export default AboutUs;
