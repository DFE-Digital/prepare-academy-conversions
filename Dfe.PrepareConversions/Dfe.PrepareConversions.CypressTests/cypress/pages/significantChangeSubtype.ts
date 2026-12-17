/// <reference types="cypress" />
import BasePage from './basePage';

export const significantChangeSubtypeOptions = [
    'Adding a satellite site',
    'Adding a specialist base to a mainstream academy',
    'Adding boarding provision (establish boarding provision)',
    'Change in type of SEN (special educational needs) provision in a special academy (redesignation)',
    'Change of age range to decrease nursery provision',
    'Change of age range to remove a nursery',
    'Change of age range to add a sixth form',
    'Change of age range to remove a sixth form',
    'Change of age range to create an all through school',
    'Change of age range at a Special/AP academy',
    'Change of age range without changing school type',
    'Change from single sex to co-educational',
    'Change from co-educational to single sex',
    'Changing the type of SEN provision a specialist base offers',
    'Expanding sixth form provision (by increasing the physical capacity)',
    'Expansion - increasing the number of pupils in a specialist base',
    'Expansion - increasing the physical capacity of a mainstream academy',
    'Expansion - increasing the planned number of pupils in a special or alternative provision academy',
    'Move from 3 tier (lower, middle and upper) to a 2 tier system (primary, secondary)',
    'Move from a 2 tier system (primary, secondary) to a 3 tier (lower, middle and upper)',
    'Reduction - decreasing the physical capacity from a mainstream academy',
    'Reduction - decreasing the physical capacity of a mainstream academy to accommodate a nursery',
    'Reducing sixth form provision (by removing physical capacity) from a mainstream academy',
    'Reduction - decreasing the planned number of pupils in a special or alternative provision academy',
    'Reduction - decreasing the number of pupils in a specialist base',
    'Removing a satellite site',
    'Removing boarding provision',
    'Removing a specialist base from a mainstream academy',
    'Removing sixth form provision',
    'Transfer academy to another site',
];

class SignificantChangeSubtype extends BasePage {
    public path = 'subtype';

    public verifyHeaderLinkVisible(): this {
        cy.getByDataTest('subtype-summary').should('be.visible').and('contain.text', 'Subtype:');
        cy.getByDataTest('subtype-link').should('be.visible');
        return this;
    }

    public verifyHeaderLinkAboveProjectOwner(): this {
        cy.getByDataTest('significant-change-project-header')
            .find('p.govuk-body')
            .then(($lines) => {
                const texts = [...$lines].map((line) => line.textContent?.trim() ?? '');
                const subtypeIndex = texts.findIndex((t) => t.startsWith('Subtype:'));
                const ownerIndex = texts.findIndex((t) => t.startsWith('Project owner:'));
                expect(subtypeIndex, 'subtype line exists').to.be.greaterThan(-1);
                expect(subtypeIndex, 'subtype line is above project owner').to.be.lessThan(ownerIndex);
            });
        return this;
    }

    public openFromHeader(): this {
        cy.getByDataTest('subtype-link').click();
        return this;
    }

    public verifyPageLoaded(): this {
        cy.checkPath(this.path);
        this.verifyHeading('Select subtype');
        cy.contains('.govuk-hint', 'Select a subtype that best describes the significant change').should('be.visible');
        return this;
    }

    public verifyAllOptionsVisible(): this {
        cy.get('.govuk-radios--small input[type="radio"]').should(
            'have.length',
            significantChangeSubtypeOptions.length
        );
        significantChangeSubtypeOptions.forEach((label) => {
            cy.contains('.govuk-radios__label', label).should('be.visible');
        });
        return this;
    }

    public selectOption(label: string): this {
        cy.contains('.govuk-radios__label', label).click();
        return this;
    }

    public verifyOptionSelected(label: string): this {
        cy.contains('.govuk-radios__label', label)
            .invoke('attr', 'for')
            .then((id) => cy.get(`#${id}`).should('be.checked'));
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

    public verifyInlineError(message: string): this {
        cy.getById('Subtype-error').should('contain.text', message);
        return this;
    }
}

const significantChangeSubtype = new SignificantChangeSubtype();

export default significantChangeSubtype;
