using SolicitorScraper.Api.Features.Solicitors;

public class SolicitorsDotComParserTests
{
    [Theory]
    [InlineData(
        "Morrish Solicitors LLP", 
        "1st Floor Malik House, 29 Manor Row, Bradford, West Yorkshire BD1 4P",
        "03333449600",
        "https://www.morrishsolicitors.com/",
        "/enquiry-form.asp?SiD=NTI5NTE&DiD=MTky", 
        "one of the leading residential property solicitors in Leeds a", 
        "/morrish-solicitors-llp.html",
        "Morrish Solicitors LLP hold the following quality marks: \r\nLexcel\r\nThe Law Society Conveyancing Quality Scheme. ")]
    [InlineData(
        "Eatons", 
        "The Old Library, 34 Darley Street, Bradford, West Yorkshire BD1 3LH",
        "01274728327",
        "http://www.eatons-solicitors.co.uk/",
        "/enquiry-form.asp?SiD=NDgxNTg&DiD=MTky", 
        "At Eatons, our property experts are ready to offer their skills and experience to help.", 
        "/eatons.html",
        "Eatons hold the following quality marks: \r\nThe Law Society Conveyancing Quality Scheme. ")]
    [InlineData(
        "Woodhall Solicitors", 
        "202 Keighley Road, Bradford, West Yorkshire BD9 4JZ",
        "01274888001",
        "",
        "", 
        "", 
        "/woodhall-solicitors.html",
        "")]
    public async Task ParseSolicitors_ForBradfordHtml_ShouldContain(
        string expectedName, string expectedAddress, string expectedPhoneNumber, 
        string expectedWebsiteUrl, string expectedEmail, string expectedDescription, 
        string expectedMoreInfoUrl, string expectedQualityMarks)
    {
        await ParseSolicitors_ForCityHtml_ShouldContain(
            "bradford", 23,
            expectedName, expectedAddress, expectedPhoneNumber,
            expectedWebsiteUrl, expectedEmail, expectedDescription,
            expectedMoreInfoUrl, expectedQualityMarks);
    }

    [Theory]
    [InlineData(
        "Cooke Painter Solicitors",
        "40 Sandy Park Road, Brislington, Bristol,  BS4 3PF",
        "01179714074",
        "",
        "",
        "",
        "/cooke-painter-solicitors.html",
        "")]
    [InlineData(
        "Daniel Woodman & Co",
        "1 – 43 High Street, Hanham, Bristol,  BS15 3DQ",
        "01179679800",
        "",
        "",
        "",
        "/daniel-woodman-and-co.html",
        "")]
    [InlineData(
        "Osborne Clarke",
        "2 Temple Back East, Temple Quay, Bristol,  BS1 6EG",
        "01179173000",
        "",
        "",
        "",
        "/osborne-clarke.html",
        "")]
    public async Task ParseSolicitors_ForBristolHtml_ShouldContain(
        string expectedName, string expectedAddress, string expectedPhoneNumber,
        string expectedWebsiteUrl, string expectedEmail, string expectedDescription,
        string expectedMoreInfoUrl, string expectedQualityMarks)
    {
        await ParseSolicitors_ForCityHtml_ShouldContain(
            "bristol", 61,
            expectedName, expectedAddress, expectedPhoneNumber,
            expectedWebsiteUrl, expectedEmail, expectedDescription,
            expectedMoreInfoUrl, expectedQualityMarks);
    }

    [Theory]
    [InlineData(
        "ANGELS SOLICITORS",
        "17 Smithford Walk, Liverpool, Merseyside L35 1SF",
        "01514806636",
        "",
        "",
        "",
        "/angels-solicitors.html",
        "")]
    [InlineData(
        "DTM Legal",
        "3rd Floor, No. 4 St Pauls Square, Liverpool, Merseyside L3 9SJ",
        "01244354800",
        "",
        "",
        "At DTM Legal, our solicitors assist you with buying or selling your home from start to finish. We aim to make the process smooth and stress-free, recognising how important this transition is for you and your family.",
        "/dtm-legal.html",
        "")]
    [InlineData(
        "Sharman & Son",
        "4 Coronation Road, Liverpool, Merseyside L23 3BJ",
        "01519320333",
        "",
        "",
        "",
        "/sharman-and-son.html",
        "")]
    public async Task ParseSolicitors_ForLiverpoolHtml_ShouldContain(
        string expectedName, string expectedAddress, string expectedPhoneNumber,
        string expectedWebsiteUrl, string expectedEmail, string expectedDescription,
        string expectedMoreInfoUrl, string expectedQualityMarks)
    {
        await ParseSolicitors_ForCityHtml_ShouldContain(
            "liverpool", 46,
            expectedName, expectedAddress, expectedPhoneNumber,
            expectedWebsiteUrl, expectedEmail, expectedDescription,
            expectedMoreInfoUrl, expectedQualityMarks);
    }

    [Theory]
    [InlineData(
        "Flint Bishop",
        "Cubo, 38 Carver Street, Sheffield,  S1 4FS",
        "03301239501",
        "",
        "",
        "We have one of the largest residential conveyancing teams in the Midlands and are renowned for our excellent customer care and for always putting our clients’ needs at the heart of our advice.",
        "/flint-bishop.html",
        "Flint Bishop hold the following quality marks: \r\nThe Law Society Conveyancing Quality Scheme. ")]
    [InlineData(
        "Taylor Bracewell",
        "The Stamp House, 52 Bank Street, Sheffield, Yorkshire S1 2DS",
        "01142721884",
        "",
        "",
        "Taylor Bracewell Conveyancing Solicitors is a dynamic and forward thinking legal firm with offices in Sheffield.",
        "/taylor-bracewell.html",
        "")]
    [InlineData(
        "Poole Alcock LLP",
        "Cubo 38, Carver Street, Sheffield, South Yorkshire S1 4FS",
        "01143215806",
        "",
        "",
        "Poole Alcock has expert conveyancing solicitors who can help you with residential property in Sheffield",
        "/poole-alcock-llp.html",
        "")]
    public async Task ParseSolicitors_ForSheffieldHtml_ShouldContain(
        string expectedName, string expectedAddress, string expectedPhoneNumber,
        string expectedWebsiteUrl, string expectedEmail, string expectedDescription,
        string expectedMoreInfoUrl, string expectedQualityMarks)
    {
        await ParseSolicitors_ForCityHtml_ShouldContain(
            "sheffield", 34,
            expectedName, expectedAddress, expectedPhoneNumber,
            expectedWebsiteUrl, expectedEmail, expectedDescription,
            expectedMoreInfoUrl, expectedQualityMarks);
    }

    [Theory]
    [InlineData(
        "QualitySolicitors",
        "Qualitysolicitors, Expert Legal Advice For Individuals And Businesses, In Over 100 Locations,",
        "08082782864",
        "https://www.qualitysolicitors.com",
        "/enquiry-form.asp?SiD=NTgzNDg&DiD=MTky",
        "If you are buying, selling, or remortgaging your home and need a Conveyancing Solicitor in Manchester, we can help. For fixed-fee quotes, email or call us today.",
        "/qualitysolicitors.html",
        "")]
    [InlineData(
        "Abacus solicitors",
        "Reedham House, 31-33 King Street West, Manchester, Lancashire M3 2PN",
        "01618330044",
        "",
        "",
        "We will make sure your transaction runs as smoothly and efficiently as possible, whether you’re buying, selling, re-mortgaging or investing.",
        "/abacus-solicitors.html",
        "")]
    [InlineData(
        "MI Soliciitors",
        "Cornwall Buildings,, 45 Newhall Street,, , Birmingham B3 3QR",
        "01213567930",
        "",
        "",
        "",
        "/mi-solic2tors.html",
        "")]
    public async Task ParseSolicitors_ForManchesterHtml_ShouldContain(
        string expectedName, string expectedAddress, string expectedPhoneNumber,
        string expectedWebsiteUrl, string expectedEmail, string expectedDescription,
        string expectedMoreInfoUrl, string expectedQualityMarks)
    {
        await ParseSolicitors_ForCityHtml_ShouldContain(
            "manchester", 75,
            expectedName, expectedAddress, expectedPhoneNumber,
            expectedWebsiteUrl, expectedEmail, expectedDescription,
            expectedMoreInfoUrl, expectedQualityMarks);
    }

    [Theory]
    [InlineData(
        "QualitySolicitors",
        "Qualitysolicitors, Expert Legal Advice For Individuals And Businesses, In Over 100 Locations,",
        "08082782864",
        "https://www.qualitysolicitors.com",
        "/enquiry-form.asp?SiD=NTgzNDg&DiD=MTky",
        "If you are buying, selling, or remortgaging your home and need a Conveyancing Solicitor in Leeds, we can help. For fixed-fee quotes, email or call us today.",
        "/qualitysolicitors.html",
        "")]
    [InlineData(
        "Knights",
        "Majestic, City Square, Leeds,  LS1 2EF",
        "01132452833",
        "",
        "",
        "Buying or selling a property can be extremely challenging. That’s why we are proud to offer a hassle-free conveyancing service covering Leeds that fits around you and your commitments.",
        "/knights.html",
        "")]
    [InlineData(
        "Ashtons Legal",
        "Suite E14, Joseph`s Well, Leeds, Yorkshire LS3 1AB",
        "01133931930",
        "",
        "",
        "We know that buying or selling your home is both stressful and exciting and we will guide you every step of the way.",
        "/ashtons-legal.html",
        "Ashtons Legal hold the following quality marks: \r\nThe Law Society Conveyancing Quality Scheme.\r\nLexcel ")]
    public async Task ParseSolicitors_ForLeedsHtml_ShouldContain(
        string expectedName, string expectedAddress, string expectedPhoneNumber,
        string expectedWebsiteUrl, string expectedEmail, string expectedDescription,
        string expectedMoreInfoUrl, string expectedQualityMarks)
    {
        await ParseSolicitors_ForCityHtml_ShouldContain(
            "leeds", 50,
            expectedName, expectedAddress, expectedPhoneNumber,
            expectedWebsiteUrl, expectedEmail, expectedDescription,
            expectedMoreInfoUrl, expectedQualityMarks);
    }

    [Theory]
    [InlineData(
        "Talbots",
        "Seymour House, 15a Frederick Road, Birmingham, West Midlands B15 1JD",
        "01214563696",
        "",
        "",
        "Whether you’re buying or selling, our conveyancing solicitors can help you through the process with ease.",
        "/talbots.html",
        "Talbots hold the following quality marks: \r\nThe Law Society Conveyancing Quality Scheme.\r\nLexcel ")]
    [InlineData(
        "Bond Adams LLP",
        "101 Soho Road, Birmingham,  B21 9SP",
        "01215238400",
        "",
        "",
        "whether you are buying or selling a house, our CQS accredited teams will assist you on your journey.",
        "/bond-adams-llp.html",
        "")]
    [InlineData(
        "Cambridge Solicitors LLP",
        "756 Warwick Rd, Birmingham, West Midlands B11 2HG",
        "01216902020",
        "",
        "",
        "",
        "/cambridge-solicitors-llp.html",
        "")]
    public async Task ParseSolicitors_ForBirminghamHtml_ShouldContain(
        string expectedName, string expectedAddress, string expectedPhoneNumber,
        string expectedWebsiteUrl, string expectedEmail, string expectedDescription,
        string expectedMoreInfoUrl, string expectedQualityMarks)
    {
        await ParseSolicitors_ForCityHtml_ShouldContain(
            "birmingham", 75,
            expectedName, expectedAddress, expectedPhoneNumber,
            expectedWebsiteUrl, expectedEmail, expectedDescription,
            expectedMoreInfoUrl, expectedQualityMarks);
    }

    [Theory]
    [InlineData(
        "HCR Law",
        "Floor 20 South, 51 Lime Street, London, Greater London EC3M 7DQ",
        "02074896320",
        "https://www.hcrlaw.com/office/london-international-hq/",
        "/enquiry-form.asp?SiD=Nzg0ODA&DiD=MTky",
        "Our clients trust us. We help them not only be compliant with the law but to run commercially successful operations. We’re with families and individuals for the moments that matter; helping protect their wealth now and for the future.",
        "/hcr-law.html",
        "HCR Law hold the following quality marks: \r\nLexcel\r\nThe Law Society Conveyancing Quality Scheme. ")]
    [InlineData(
        "Fisher Jones Greenwood LLP",
        "104 – 106 Kings Avenue, Holland-on-sea, Essex CO15 5EP",
        "01255818900",
        "http://www.fjg.co.uk",
        "/enquiry-form.asp?SiD=NzE5MTY&DiD=MTky",
        "Our team of qualified Solicitors and Conveyancers offer a wealth of experience in handling house sales, purchases, leases, and land transactions",
        "/fisher-jones-greenwood-llp.html",
        "Fisher Jones Greenwood LLP hold the following quality marks: \r\nLexcel\r\nThe Law Society Conveyancing Quality Scheme. ")]
    [InlineData(
        "Cartwright King",
        "79 College Road, Harrow, London HA1 1BD",
        "03458941622",
        "",
        "",
        "Our property and conveyancing solicitors in London are here to help with any questions regarding property, land disputes, or freehold purchases. Contact our specialist solicitors for your UK conveyancing matters today.",
        "/cartwright-king.html",
        "")]
    public async Task ParseSolicitors_ForLondonHtml_ShouldContain(
        string expectedName, string expectedAddress, string expectedPhoneNumber,
        string expectedWebsiteUrl, string expectedEmail, string expectedDescription,
        string expectedMoreInfoUrl, string expectedQualityMarks)
    {
        await ParseSolicitors_ForCityHtml_ShouldContain(
            "london", 75,
            expectedName, expectedAddress, expectedPhoneNumber,
            expectedWebsiteUrl, expectedEmail, expectedDescription,
            expectedMoreInfoUrl, expectedQualityMarks);
    }

    private static async Task ParseSolicitors_ForCityHtml_ShouldContain(
        string city, int expectedResultCount,
        string expectedName, string expectedAddress, string expectedPhoneNumber,
        string expectedWebsiteUrl, string expectedEmail, string expectedDescription,
        string expectedMoreInfoUrl, string expectedQualityMarks)
    {
        // Arrange
        var expectedSolicitor = new ParsedResultItem(
            Name: expectedName,
            Address: expectedAddress,
            PhoneNumber: expectedPhoneNumber,
            WebsiteUrl: expectedWebsiteUrl,
            Email: expectedEmail,
            Description: expectedDescription,
            MoreInfoUrl: expectedMoreInfoUrl,
            QualityMarks: expectedQualityMarks);
        var parser = new SolicitorsDotComParser();
        string rawHtml = await File.ReadAllTextAsync($"solicitors.com/conveyancing+{city}.html");

        // Act
        var results = parser.ParseSolicitors(rawHtml);

        // Assert
        Assert.Equal(expectedResultCount, results.Length);
        Assert.Contains(expectedSolicitor, results);
    }
}
