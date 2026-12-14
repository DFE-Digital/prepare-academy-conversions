/// <reference types="cypress" />
import BasePage from './basePage';

class SignificantChangeAcademyPerformanceConcerns extends BasePage {
    public path = 'academy-performance-concerns';

    public verifyPageLoaded(): this {
        cy.checkPath(this.path);
        this.verifyHeading('Academy performance concerns');
        cy.contains(
            'legend',
            'Are there any existing performance concerns that would make it a risk to increase SEN pupil places?'
        ).should('be.visible');
        return this;
    }

    public verifySupportingEvidencePresent(): this {
        cy.getByDataTest('supporting-evidence').should('exist');
        return this;
    }

    public verifyAdditionalInformationVisible(visible: boolean): this {
        cy.getByDataTest('additional-information').should(visible ? 'be.visible' : 'not.be.visible');
        return this;
    }

    public selectNotApplicable(): this {
        cy.getByDataTest('not-applicable').check();
        return this;
    }

    public enterAdditionalInformation(value: string): this {
        cy.getByDataTest('additional-information').clear();
        cy.getByDataTest('additional-information').type(value);
        return this;
    }

    public enterSupportingEvidence(value: string): this {
        cy.getByDataTest('supporting-evidence').clear();
        cy.getByDataTest('supporting-evidence').type(value);
        return this;
    }
}

const significantChangeAcademyPerformanceConcerns = new SignificantChangeAcademyPerformanceConcerns();

export default significantChangeAcademyPerformanceConcerns;
