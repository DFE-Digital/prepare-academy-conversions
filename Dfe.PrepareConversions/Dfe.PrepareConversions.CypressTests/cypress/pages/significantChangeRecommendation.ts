/// <reference types="cypress" />
import BasePage from './basePage';

class SignificantChangeRecommendation extends BasePage {
    public path = 'significant-change-recommendation';

    public verifyPageLoaded(): this {
        return this.verifyPageLoadedWithLegend('Significant change recommendation', 'Recommendation');
    }

    public verifyAllOptionsPresent(): this {
        cy.getByDataTest('approve-radio').should('exist');
        cy.getByDataTest('approve-with-conditions-radio').should('exist');
        cy.getByDataTest('withdraw-radio').should('exist');
        cy.getByDataTest('decline-radio').should('exist');
        return this;
    }

    public selectApprove(): this {
        cy.getByDataTest('approve-radio').check();
        return this;
    }

    public selectApproveWithConditions(): this {
        cy.getByDataTest('approve-with-conditions-radio').check();
        return this;
    }

    public selectDecline(): this {
        cy.getByDataTest('decline-radio').check();
        return this;
    }

    public selectWithdraw(): this {
        cy.getByDataTest('withdraw-radio').check();
        return this;
    }

    public verifyDetailsVisible(option: 'approve-with-conditions' | 'withdraw' | 'decline'): this {
        cy.getByDataTest(`${option}-more-information`).should('be.visible');
        return this;
    }

    public verifyAllDetailsHidden(): this {
        ['approve-with-conditions', 'withdraw', 'decline'].forEach((option) => {
            cy.getByDataTest(`${option}-more-information`).should('not.be.visible');
        });
        return this;
    }

    public enterDetails(option: 'approve-with-conditions' | 'withdraw' | 'decline', details: string): this {
        cy.getByDataTest(`${option}-more-information`).clear().type(details);
        return this;
    }

    public save(): this {
        cy.getById('save-and-continue-button').click();
        return this;
    }

    public verifyErrorSummaryContains(message: string): this {
        cy.get('.govuk-error-summary').should('be.visible').and('contain.text', message);
        return this;
    }

    public verifyInlineError(field: string, message: string): this {
        cy.getById(`${field}-error`).should('contain.text', message);
        return this;
    }
}

const significantChangeRecommendation = new SignificantChangeRecommendation();

export default significantChangeRecommendation;
