export type Language = "fi" | "en";

export const translations = {
  fi: {
    feedback: {
      title: "Lähetä palautetta",
      privacyNote:
        "Tiliä ei tarvita. Älä liitä viestiin CSV-sisältöä, tapahtumatietoja tai muita taloudellisia tietoja. Vain tämä lomake lähetetään, ei tiedostojasi tai raporttejasi.",
      categoryLabel: "Tyyppi",
      categories: { bug: "Virhe", feature: "Ominaisuustoive", general: "Yleinen" },
      messageLabel: "Viesti",
      emailLabel: "Sähköposti (valinnainen, vain jos haluat vastauksen)",
      submit: "Lähetä palaute",
      status: {
        sent: "Kiitos, palautteesi lähetettiin.",
        error: "Lähetys epäonnistui. Yritä myöhemmin uudelleen.",
        rateLimited: "Liian monta viestiä. Yritä myöhemmin uudelleen.",
        rejected:
          "Viestiä ei hyväksytty. Tarkista kentät ja poista CSV- tai tapahtumatiedot.",
      },
    },
    app: {
      testNotice: {
        title: "Testiversio",
        items: [
          "Tämä palvelu on testiversio.",
          "Palvelu ei peri maksua.",
          "Tulokset eivät ole veroneuvontaa.",
          "Tarkista tulokset lähdetietoja vasten ennen käyttöä.",
        ],
      },
      title: "Kryptoveroraportit",
      subtitle:
        "Luo luovutusvoittolaskelmat valitsemasi välittäjän tapahtumatiedoista.",
      brandEyebrow: "RAPORTOINTITYÖKALU",
      languageLabel: "Kieli",
      faqLink: "UKK",
      faqTitle: "Usein kysytyt kysymykset",
      faqBack: "Takaisin päänäkymään",
      accountLabel: "Tili",
      signedIn: "Kirjautuneena",
      logIn: "Kirjaudu sisään",
      logOut: "Kirjaudu ulos",
      welcomeEyebrow: "KRYPTOVAROJEN VERORAPORTOINTI",
      welcomeTitle: "Selkeyttä kryptovarojen verotukseen.",
      welcomeDescription:
        "Muunna tuettujen välittäjien tapahtumatiedot valuuttakohtaisiksi luovutusvoittolaskelmiksi. Tarkista raportti ennen tietojen ilmoittamista.",
      welcomeFootnote: "Raportti on suuntaa-antava eikä korvaa veroneuvontaa.",
      oidcNotConfigured:
        "Kirjautuminen ei ole käytössä. Palvelun ylläpitäjän tulee määrittää OIDC-asetukset.",
      dashboardEyebrow: "OMA TYÖTILA",
      dashboardTitle: "Luo veroraportti",
      dashboardDescription:
        "Valitse välittäjä ja lataa täydellinen tapahtumaraporttisi.",
      brokersTitle: "Välittäjät",
      coinmotionDescription: "CSV-tuonti",
      available: "Saatavilla",
      moreBrokers: "Lisää välittäjiä tulossa",
      planned: "Suunnitteilla",
      howItWorks: "Käyttöohje",
      steps: [
        "Vie välittäjän tapahtumat CSV-tiedostoon.",
        "Hyväksy vastuuvapauslauseke ja lataa tiedosto.",
        "Lataa zip-paketti, jossa on PDF-raportit valuutoittain.",
      ],
    },
    brokerModal: {
      title: "Luo luovutusvoittoraportti",
      uploadTitle: "Lataa CSV",
      uploadDescription:
        "Palvelu palauttaa zip-paketin, jossa on PDF-raportit valuutoittain.",
      completenessWarning:
        "Lataa täydellinen Coinmotion-vienti ajalta: ostot, myynnit, tilisiirrot ja kulut. Älä muokkaa määriä tai lisää tasapainottavia rivejä. Palvelu ei voi ratkaista, onko pieni ero verotuksessa merkityksetön.",
      yearLabel: "Raportin vuosi (valinnainen)",
      yearHint: "Valitse raporttivuosi tai kaikki vuodet.",
      allYears: "Kaikki vuodet",
      previousYear: "Edellinen vuosi",
      nextYear: "Seuraava vuosi",
      chooseFile: "Valitse tiedosto",
      noFile: "Ei tiedostoa valittuna",
      generate: "Luo raportti",
      generating: "Luodaan...",
      supportTitle: "Raportti valmis",
      supportDescription: "Luovutusvoittolaskelma on luotu.",
      transactionsProcessed: "Käsitellyt tapahtumat:",
      totalSalesVolume: "Myyntivolyymi:",
      totalProfitLoss: "Voitto/tappio:",
      quoteTitle: "Hinta-arvio",
      quoteTransactions: "Tapahtumia (n):",
      quoteAverage: "Keskiarvo / tapahtuma:",
      quoteBase: "Perusmaksu:",
      quoteVariable: "Muuttuva osa (väh. 1 €):",
      quoteTotal: "Yhteensä:",
      download: "Lataa zip",
      donateTitle: "Tue",
      donateDescription:
        "Jos työkalu säästi aikaasi, voit halutessasi tukea jatkokehitystä.",
      previous: "Edellinen",
      next: "Seuraava",
      success: "Raportti on valmis. Lataa zip nähdäksesi PDF:t.",
      errors: {
        fileRequired: "Valitse CSV-tiedosto ensin.",
        yearFormat: "Vuoden tulee olla muodossa VVVV.",
        uploadFailed: "Lataus epäonnistui.",
        downloadFailed: "Lataus epäonnistui.",
        downloadExpired:
          "Lataus epäonnistui. Raportti on saattanut vanhentua. Luo uusi raportti.",
        reconciliation:
          "Tietomäärän täsmäytys ei täsmää. Tarkista alkuperäinen Coinmotion-vienti ja muut lompakot tai pörssit. Älä lisää keinotekoista nollariviä.",
        deficitLine:
          "{asset}: saatavilla {available}, tarvitaan {requested}, erotus {difference} (rivi {row}, {time})",
        deficitUnknownRow: "?",
      },
      enlargeVideo: "Klikkaa suurentaaksesi",
      close: "Sulje",
    },
    brokers: {
      coinmotion: {
        name: "Coinmotion",
        videoTitle: "Video-ohje",
        videoDescription: "Lisää tähän lyhyt opastusvideo.",
        instructionsTitle: "Miten saan tapahtumaraportin CSV-muodossa",
        instructionsSteps: [
          "Avaa Coinmotion ja siirry raportointiin.",
          "Tapahtumaraportit kohdassa klikkaa 'Lataa CSV tiedosto'.",
          "Tiedosto tallentuu tietokoneellesi ja voit ladata sen tänne.",
        ],
        disclaimerTitle: "Vastuuvapauslauseke",
        disclaimerParagraphs: [
          "Tämä palvelu tuottaa automaattisesti laskennallisen raportin Coinmotionin transaktiotietojen perusteella.",
          "Raportti on suuntaa-antava eikä ole veroneuvontaa.",
          "Käyttäjä vastaa itse tietojen oikeellisuudesta ja veroilmoitukselle ilmoitettavista tiedoista.",
          "Palvelu ei vastaa mahdollisista veroseuraamuksista tai virheistä, jotka aiheutuvat raportin käytöstä.",
        ],
        disclaimerAcknowledge:
          "Ymmärrän, että raportti on suuntaa-antava eikä korvaa virallista veroneuvontaa.",
      },
    },
  },
  en: {
    feedback: {
      title: "Send feedback",
      privacyNote:
        "No account needed. Do not include CSV content, transaction data or other financial information. Only this form is sent, never your files or reports.",
      categoryLabel: "Type",
      categories: { bug: "Bug", feature: "Feature request", general: "General" },
      messageLabel: "Message",
      emailLabel: "Email (optional, only if you want a reply)",
      submit: "Send feedback",
      status: {
        sent: "Thank you, your feedback was sent.",
        error: "Sending failed. Please try again later.",
        rateLimited: "Too many messages sent. Please try again later.",
        rejected:
          "The message was not accepted. Check the fields and remove any CSV or transaction data.",
      },
    },
    app: {
      testNotice: {
        title: "Test version",
        items: [
          "This service is a test version.",
          "No payment is collected.",
          "Results are not tax advice.",
          "Check the results against your source data before relying on them.",
        ],
      },
      title: "Crypto Tax Reports",
      subtitle:
        "Generate capital gains reports from your broker transaction statements.",
      brandEyebrow: "REPORTING TOOL",
      languageLabel: "Language",
      faqLink: "FAQ",
      faqTitle: "Frequently asked questions",
      faqBack: "Back to main page",
      accountLabel: "Account",
      signedIn: "Signed in",
      logIn: "Log in",
      logOut: "Log out",
      welcomeEyebrow: "CRYPTO TAX REPORTING",
      welcomeTitle: "Make crypto tax reporting clearer.",
      welcomeDescription:
        "Turn transaction exports from supported brokers into capital gains calculations by currency. Review the report before using the figures in your tax return.",
      welcomeFootnote:
        "Reports are informational and do not replace tax advice.",
      oidcNotConfigured:
        "Sign-in is unavailable. The service administrator must configure OIDC.",
      dashboardEyebrow: "YOUR WORKSPACE",
      dashboardTitle: "Create a tax report",
      dashboardDescription:
        "Choose a broker and upload your complete transaction statement.",
      brokersTitle: "Brokers",
      coinmotionDescription: "CSV import",
      available: "Available",
      moreBrokers: "More brokers coming",
      planned: "Planned",
      howItWorks: "How it works",
      steps: [
        "Export your broker transaction statement as CSV.",
        "Review the disclaimer and upload the file.",
        "Download a zip containing PDF reports per currency.",
      ],
    },
    brokerModal: {
      title: "Generate tax report",
      uploadTitle: "Upload CSV",
      uploadDescription: "Returns a zip file with one PDF report per currency.",
      completenessWarning:
        "Upload the complete Coinmotion export for the period, including buys, sales, transfers, and fees. Do not edit quantities or add balancing rows. The service cannot determine whether a small difference is immaterial for tax purposes.",
      yearLabel: "Report year (optional)",
      yearHint: "Choose a report year or include all years.",
      allYears: "All years",
      previousYear: "Previous year",
      nextYear: "Next year",
      chooseFile: "Choose file",
      noFile: "No file selected",
      generate: "Generate report",
      generating: "Generating...",
      supportTitle: "Report ready",
      supportDescription: "Your report has been generated.",
      transactionsProcessed: "Transactions processed:",
      totalSalesVolume: "Total sales volume:",
      totalProfitLoss: "Total profit/loss:",
      quoteTitle: "Quote",
      quoteTransactions: "Transactions (n):",
      quoteAverage: "Average value / transaction:",
      quoteBase: "Base fee:",
      quoteVariable: "Variable part (min 1 €):",
      quoteTotal: "Total:",
      download: "Download zip",
      donateTitle: "Support the developer",
      donateDescription:
        "If this tool saved you time, consider supporting future development.",
      previous: "Previous",
      next: "Next",
      success: "Report is ready. Download the zip to view PDFs.",
      errors: {
        fileRequired: "Select a CSV file first.",
        yearFormat: "Year must be in YYYY format.",
        uploadFailed: "Upload failed.",
        downloadFailed: "Download failed.",
        downloadExpired:
          "Download failed. Report may have expired. Generate again.",
        reconciliation:
          "Inventory reconciliation failed. Check the original Coinmotion export and other wallets or exchanges. Do not add an artificial zero-cost row.",
        deficitLine:
          "{asset}: {available} available, {requested} requested, difference {difference} (row {row}, {time})",
        deficitUnknownRow: "?",
      },
      enlargeVideo: "Click to enlarge",
      close: "Close",
    },
    brokers: {
      coinmotion: {
        name: "Coinmotion",
        videoTitle: "Video guide",
        videoDescription: "Add a short walkthrough clip here.",
        instructionsTitle: "How to export your CSV",
        instructionsSteps: [
          "Open Coinmotion and navigate to transactions.",
          "Choose the CSV export for the full date range.",
          "Save the CSV file to your computer.",
        ],
        disclaimerTitle: "Disclaimer",
        disclaimerParagraphs: [
          "This service generates an automated report based on transaction data from Coinmotion.",
          "The report is for informational purposes only and does not constitute tax advice.",
          "You are responsible for verifying the accuracy of the data submitted to tax authorities.",
          "The service provider is not responsible for any tax consequences resulting from use of this report.",
        ],
        disclaimerAcknowledge:
          "I understand that this report is informational only and does not replace official tax advice.",
      },
    },
  },
} as const;
